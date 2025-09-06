using Domain.Models;
using Domain.Interfaces.Repositories;
using Npgsql;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Domain.Enums;

namespace DataAccess.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly ILogger<TicketRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public TicketRepository(
        ILogger<TicketRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO ticket (id, session_seat_id, session_id, price, status)
                    VALUES (@id, @sessionSeatId, @sessionId, @price, @status)
                    RETURNING id, session_seat_id, session_id, price, status";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new TicketDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDouble(3),
                        (TicketStatusEnum)reader.GetInt32(4)
                    ).ToDomain(),
                    new NpgsqlParameter("id", ticket.Id),
                    new NpgsqlParameter("sessionSeatId", ticket.SessionSeatId),
                    new NpgsqlParameter("sessionId", ticket.SessionId),
                    new NpgsqlParameter("price", ticket.Price),
                    new NpgsqlParameter("status", (int)ticket.Status)
                );
            });

            _logger.LogTrace("Successfully added ticket with ID {TicketId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding ticket");
            throw new TicketRepositoryException("Failed to add ticket", ex);
        }
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_seat_id, session_id, price, status
                    FROM ticket
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new TicketDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDouble(3),
                            (TicketStatusEnum)reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Ticket with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Ticket with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by id {Id}", id);
            throw new TicketRepositoryException($"Failed to get ticket by id {id}", ex);
        }
    }

    public async Task<Ticket?> GetBySessionSeatIdAsync(Guid sessionSeatId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_seat_id, session_id, price, status
                    FROM ticket
                    WHERE session_seat_id = @sessionSeatId";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new TicketDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDouble(3),
                            (TicketStatusEnum)reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("sessionSeatId", sessionSeatId)
                    );

                    _logger.LogTrace("Ticket with sessionSeatId {Id} found", sessionSeatId);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Ticket with sessionSeatId {Id} not found", sessionSeatId);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by sessionSeatId {Id}", sessionSeatId);
            throw new TicketRepositoryException($"Failed to get ticket by sessionSeatId {sessionSeatId}", ex);
        }
    }

    public async Task<IEnumerable<Ticket>> GetBySessionIdAsync(Guid sessionId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_seat_id, session_id, price, status
                    FROM ticket
                    WHERE session_id = @sessionId";

                var results = new List<Ticket>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("sessionId", sessionId));

                while (await reader.ReadAsync())
                {
                    var ticket = new TicketDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDouble(3),
                        (TicketStatusEnum)reader.GetInt32(4));
                    results.Add(ticket.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} tickets for session {SessionId}", results.Count, sessionId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for session {SessionId}", sessionId);
            throw new TicketRepositoryException($"Failed to get tickets for session {sessionId}", ex);
        }
    }

    public async Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT t.id, t.session_seat_id, t.session_id, t.price, t.status
                    FROM ticket t
                    JOIN booking b ON t.id = b.ticket_id
                    WHERE b.user_id = @userId";

                var results = new List<Ticket>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("userId", userId));

                while (await reader.ReadAsync())
                {
                    var ticket = new TicketDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDouble(3),
                        (TicketStatusEnum)reader.GetInt32(4));
                    results.Add(ticket.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} tickets for user {UserId}", results.Count, userId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets for user {UserId}", userId);
            throw new TicketRepositoryException($"Failed to get tickets for user {userId}", ex);
        }
    }

    public async Task<Ticket> UpdateAsync(Ticket ticket)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE ticket
                    SET 
                        session_seat_id = @sessionSeatId,
                        session_id = @sessionId,
                        price = @price,
                        status = @status
                    WHERE id = @id
                    RETURNING id, session_seat_id, session_id, price, status";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new TicketDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDouble(3),
                            (TicketStatusEnum)reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", ticket.Id),
                        new NpgsqlParameter("sessionSeatId", ticket.SessionSeatId),
                        new NpgsqlParameter("sessionId", ticket.SessionId),
                        new NpgsqlParameter("price", ticket.Price),
                        new NpgsqlParameter("status", (int)ticket.Status)
                    );

                    _logger.LogTrace("Ticket with id {Id} updated successfully", ticket.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Ticket with id {Id} not found for update", ticket.Id);
                    throw new KeyNotFoundException($"Ticket with id {ticket.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket with id {Id}", ticket.Id);
            throw new TicketRepositoryException($"Failed to update ticket with id {ticket.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM ticket WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed ticket with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table ticket");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session ticket. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing ticket with id {Id}", id);
            throw new TicketRepositoryException($"Failed to remove ticket with id {id}", ex);
        }
    }
}
