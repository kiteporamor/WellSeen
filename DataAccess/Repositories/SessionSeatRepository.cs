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

public class SessionSeatRepository : ISessionSeatRepository
{
    private readonly ILogger<SessionSeatRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public SessionSeatRepository(
        ILogger<SessionSeatRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<SessionSeat> AddAsync(SessionSeat sessionSeat)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO session_seat (id, session_id, seat_id, status)
                    VALUES (@id, @sessionId, @seatId, @status)
                    RETURNING id, session_id, seat_id, status";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new SessionSeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        (SessionSeatStatusEnum)reader.GetInt32(3)
                    ).ToDomain(),
                    new NpgsqlParameter("id", sessionSeat.Id),
                    new NpgsqlParameter("sessionId", sessionSeat.SessionId),
                    new NpgsqlParameter("seatId", sessionSeat.SeatId),
                    new NpgsqlParameter("status", (int)sessionSeat.Status)
                );
            });

            _logger.LogTrace("Successfully added session seat with ID {SessionSeatId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding session seat");
            throw new SessionSeatRepositoryException("Failed to add session seat", ex);
        }
    }

    public async Task<SessionSeat?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_id, seat_id, status
                    FROM session_seat
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SessionSeatDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            (SessionSeatStatusEnum)reader.GetInt32(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Session seat with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Session seat with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seat by id {Id}", id);
            throw new SessionSeatRepositoryException($"Failed to get session seat by id {id}", ex);
        }
    }

    public async Task<IEnumerable<SessionSeat>> GetBySessionIdAsync(Guid sessionId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_id, seat_id, status
                    FROM session_seat
                    WHERE session_id = @sessionId";

                var results = new List<SessionSeat>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("sessionId", sessionId));

                while (await reader.ReadAsync())
                {
                    var sessionSeat = new SessionSeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        (SessionSeatStatusEnum)reader.GetInt32(3));
                    results.Add(sessionSeat.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} session seats for session {SessionId}", results.Count, sessionId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for session {SessionId}", sessionId);
            throw new SessionSeatRepositoryException($"Failed to get session seats for session {sessionId}", ex);
        }
    }

    public async Task<IEnumerable<SessionSeat>> GetBySeatIdAsync(Guid seatId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, session_id, seat_id, status
                    FROM session_seat
                    WHERE seat_id = @seatId";

                var results = new List<SessionSeat>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("seatId", seatId));

                while (await reader.ReadAsync())
                {
                    var sessionSeat = new SessionSeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        (SessionSeatStatusEnum)reader.GetInt32(3));
                    results.Add(sessionSeat.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} session seats for seat {SeatId}", results.Count, seatId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for seat {SeatId}", seatId);
            throw new SessionSeatRepositoryException($"Failed to get session seats for seat {seatId}", ex);
        }
    }

    public async Task<SessionSeat> UpdateStatusAsync(Guid id, SessionSeatStatusEnum status)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE session_seat
                    SET status = @status
                    WHERE id = @id
                    RETURNING id, session_id, seat_id, status";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SessionSeatDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            (SessionSeatStatusEnum)reader.GetInt32(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id),
                        new NpgsqlParameter("status", (int)status)
                    );

                    _logger.LogTrace("Session seat with id {Id} status updated to {Status}", id, status);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Session seat with id {Id} not found for update", id);
                    throw new KeyNotFoundException($"Session seat with id {id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session seat status with id {Id}", id);
            throw new SessionSeatRepositoryException($"Failed to update session seat status with id {id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM session_seat WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed session seat with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing session seat with id {Id}", id);
            throw new SessionSeatRepositoryException($"Failed to remove session seat with id {id}", ex);
        }
    }
}
