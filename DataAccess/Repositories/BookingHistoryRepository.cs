using Domain.Models;
using Domain.Interfaces.Repositories;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Enums;
using Npgsql;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace DataAccess.Repositories;

public class BookingHistoryRepository : IBookingHistoryRepository
{
    private readonly ILogger<BookingHistoryRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public BookingHistoryRepository(
        ILogger<BookingHistoryRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<BookingHistory> AddAsync(BookingHistory history)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                var historyDb = history.ToDb();
                const string sql = @"
                    INSERT INTO booking_history 
                        (id, booking_id, user_id, session_id, old_status, new_status, change_time)
                    VALUES 
                        (@id, @bookingId, @userId, @sessionId, @oldStatus, @newStatus, @changeTime)
                    RETURNING id, booking_id, user_id, session_id, old_status, new_status, change_time";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new BookingHistoryDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetGuid(3),
                        (BookingStatusEnum)reader.GetInt32(4),
                        (BookingStatusEnum)reader.GetInt32(5),
                        reader.GetDateTime(6)
                    ).ToDomain(),
                    new NpgsqlParameter("id", historyDb.Id),
                    new NpgsqlParameter("bookingId", historyDb.BookingId),
                    new NpgsqlParameter("userId", historyDb.UserId),
                    new NpgsqlParameter("sessionId", historyDb.SessionId),
                    new NpgsqlParameter("oldStatus", (int)historyDb.OldStatus),
                    new NpgsqlParameter("newStatus", (int)historyDb.NewStatus),
                    new NpgsqlParameter("changeTime", historyDb.ChangeTime)
                );
            });

            _logger.LogTrace("Booking history record added. ID: {Id}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding booking history");
            throw new BookingHistoryRepositoryException("Failed to add booking history", ex);
        }
    }

    public async Task<BookingHistory?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, booking_id, user_id, session_id, old_status, new_status, change_time
                    FROM booking_history
                    WHERE id = @id";

                var result = await transaction.QuerySingleAsync(
                    sql,
                    reader => new BookingHistoryDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetGuid(3),
                        reader.IsDBNull(4) ? (BookingStatusEnum?)null : (BookingStatusEnum)reader.GetInt32(4),
                        (BookingStatusEnum)reader.GetInt32(5),
                        reader.GetDateTime(6)
                    ).ToDomain(),
                    new NpgsqlParameter("id", id)
                );

                _logger.LogTrace("Retrieved booking history by ID: {Id}", id);
                return result;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
        {
            _logger.LogTrace("Booking history not found by ID: {Id}", id);
            return null;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history by ID: {Id}", id);
            throw new BookingHistoryRepositoryException($"Failed to get booking history by ID {id}", ex);
        }
    }

    public async Task<IEnumerable<BookingHistory>> GetBySessionIdAsync(Guid sessionId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, booking_id, user_id, session_id, old_status, new_status, change_time
                    FROM booking_history
                    WHERE session_id = @sessionId
                    ORDER BY change_time DESC";

                var results = new List<BookingHistory>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("sessionId", sessionId));

                while (await reader.ReadAsync())
                {
                    var history = new BookingHistoryDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetGuid(3),
                        reader.IsDBNull(4) ? (BookingStatusEnum?)null : (BookingStatusEnum)reader.GetInt32(4),
                        (BookingStatusEnum)reader.GetInt32(5),
                        reader.GetDateTime(6));
                    results.Add(history.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} booking history records for session ID: {SessionId}", 
                    results.Count, sessionId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history by session ID: {SessionId}", sessionId);
            throw new BookingHistoryRepositoryException(
                $"Failed to get booking history by session ID {sessionId}", ex);
        }
    }

    public async Task<IEnumerable<BookingHistory>> GetByBookingIdAsync(Guid bookingId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, booking_id, user_id, session_id, old_status, new_status, change_time
                    FROM booking_history
                    WHERE booking_id = @bookingId
                    ORDER BY change_time DESC";

                var results = new List<BookingHistory>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("bookingId", bookingId));

                while (await reader.ReadAsync())
                {
                    var history = new BookingHistoryDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetGuid(3),
                        reader.IsDBNull(4) ? (BookingStatusEnum?)null : (BookingStatusEnum)reader.GetInt32(4),
                        (BookingStatusEnum)reader.GetInt32(5),
                        reader.GetDateTime(6));
                    results.Add(history.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} booking history records for booking ID: {BookingId}", 
                    results.Count, bookingId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history by booking ID: {BookingId}", bookingId);
            throw new BookingHistoryRepositoryException(
                $"Failed to get booking history by booking ID {bookingId}", ex);
        }
    }
    
    public async Task<IEnumerable<BookingHistory>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, booking_id, user_id, session_id, old_status, new_status, change_time
                    FROM booking_history
                    ORDER BY change_time DESC";

                var results = new List<BookingHistory>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var history = new BookingHistoryDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetGuid(3),
                        reader.IsDBNull(4) ? (BookingStatusEnum?)null : (BookingStatusEnum)reader.GetInt32(4),
                        (BookingStatusEnum)reader.GetInt32(5),
                        reader.GetDateTime(6));
                    results.Add(history.ToDomain());
                }

                _logger.LogTrace("Retrieved all booking history records. Count: {Count}", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all booking history records");
            throw new BookingHistoryRepositoryException("Failed to get all booking history records", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM booking_history WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Removed booking history record. ID: {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking history");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking history. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing booking history record. ID: {Id}", id);
            throw new BookingHistoryRepositoryException($"Failed to remove booking history record {id}", ex);
        }
    }
}
