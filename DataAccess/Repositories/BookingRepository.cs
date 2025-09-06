using Domain.Models;
using Domain.Interfaces;
using Npgsql;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using NpgsqlTypes;

namespace DataAccess.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ILogger<BookingRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public BookingRepository(
        ILogger<BookingRepository> logger, 
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Booking> AddAsync(BookTicketParams bookingParams)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                SELECT 
                    booking_id,
                    ticket_id,
                    user_id,
                    booking_time,
                    status
                FROM book_ticket(
                    @userId, 
                    @sessionSeatId)";
    
                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new Booking(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3),
                        (BookingStatusEnum)reader.GetInt32(4)
                    ),
                    new NpgsqlParameter("userId", bookingParams.UserId),
                    new NpgsqlParameter("sessionSeatId", bookingParams.SessionSeatId)
                );
            });
    
            _logger.LogInformation("Booking created: {BookingId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied for booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (PostgresException ex) when (ex.Message.Contains("Место уже занято или не существует"))
        {
            _logger.LogWarning("Seat not available: {SessionSeatId}", bookingParams.SessionSeatId);
            throw new SeatNotAvailableException(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create booking");
            throw new BookingRepositoryException("Booking creation failed", ex);
        }
    }
    
    public async Task<Booking?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, ticket_id, user_id, booking_time, status
                    FROM booking
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new BookingDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDateTime(3),
                            (BookingStatusEnum)reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Booking with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Booking with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking by id {Id}", id);
            throw new BookingRepositoryException($"Failed to get booking by id {id}", ex);
        }
    }

    public async Task<IEnumerable<BookingView?>> GetAllDetailedByUserIdAsync(Guid userId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT 
                        b.id AS booking_id,
                        d.session_start,
                        d.movie_title,
                        d.hall_title,
                        d.seat_row,
                        d.seat_number,
                        d.base_price,
                        d.calculated_discount,
                        d.bonus_discount,
                        d.final_price,
                        b.status AS booking_status
                    FROM booking b
                    CROSS JOIN LATERAL get_booking_details(b.id) AS d
                    WHERE b.user_id = @userId
                    ORDER BY d.session_start DESC";
                
                var results = new List<BookingView>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("userId", userId));

                while (await reader.ReadAsync())
                {
                    var booking = new BookingViewDb(
                        reader.GetGuid(0), // booking_id
                        reader.GetDateTime(1), // session_start
                        reader.GetString(2), // movie_title
                        reader.GetString(3), // hall_title
                        reader.GetInt32(4), // seat_row
                        reader.GetInt32(5), // seat_number
                        (double)reader.GetDecimal(6), // base_price
                        (double)reader.GetDecimal(7), // calculated_discount
                        (double)reader.GetDecimal(8), // bonus_discount
                        (double)reader.GetDecimal(9), // booking_status
                        (BookingStatusEnum)reader.GetInt32(10), // status
                        reader.GetBoolean(11) 
                    );
                    results.Add(booking.ToDomain());
                }

                _logger.LogTrace("Found {Count} bookings for user {UserId}", results, userId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing user bookings for {UserId}", userId);
            throw new PermissionDeniedRepositoryException(
                $"Access denied to user {userId} bookings. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting detailed bookings for user {UserId}", userId);
            throw new BookingRepositoryException($"Failed to get detailed bookings for user {userId}", ex);
        }
    }
   
    public async Task<BookingView?> GetDetailedByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT 
                        id,
                        session_start,
                        movie_title,
                        hall_title,
                        seat_row,
                        seat_number,
                        base_price,
                        calculated_discount,
                        bonus_discount,
                        final_price,
                        status,
                        is_active
                    FROM get_booking_details(@id)";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new BookingViewDb(
                            reader.GetGuid(0),               // id
                            reader.GetDateTime(1),        // session_start
                            reader.GetString(2),         // movie_title
                            reader.GetString(3),         // hall_title
                            reader.GetInt32(4),          // seat_row
                            reader.GetInt32(5),          // seat_number
                            (double)reader.GetDecimal(6),        // base_price
                            (double)reader.GetDecimal(7),        // calculated_discount
                            (double)reader.GetDecimal(8),        // bonus_discount
                            (double)reader.GetDecimal(9),          // final_price
                            (BookingStatusEnum)reader.GetInt32(10), // status
                            reader.GetBoolean(11)             // isActive
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Detailed booking with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Detailed booking with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing booking details");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking details. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting detailed booking by id {Id}", id);
            throw new BookingRepositoryException($"Failed to get detailed booking by id {id}", ex);
        }
    }

    public async Task<IEnumerable<Booking?>> GetByUserIdAsync(Guid userId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, ticket_id, user_id, booking_time, status
                    FROM booking
                    WHERE user_id = @userId";

                var results = new List<Booking>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("userId", userId));

                while (await reader.ReadAsync())
                {
                    var booking = new BookingDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3),
                        (BookingStatusEnum)reader.GetInt32(4));
                    results.Add(booking.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} bookings for user {UserId}", results.Count, userId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user {UserId}", userId);
            throw new BookingRepositoryException($"Failed to get bookings for user {userId}", ex);
        }
    }

    public async Task<IEnumerable<Booking?>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, ticket_id, user_id, booking_time, status
                    FROM booking";

                var results = new List<Booking>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var booking = new BookingDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3),
                        (BookingStatusEnum)reader.GetInt32(4));
                    results.Add(booking.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} bookings", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all bookings");
            throw new BookingRepositoryException("Failed to get all bookings", ex);
        }
    }

    public async Task<Booking> UpdateAsync(Booking booking)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                var bookingDb = booking.ToDb();
                const string sql = @"
                    UPDATE booking
                    SET 
                        ticket_id = @ticketId,
                        user_id = @userId,
                        booking_time = @bookingTime,
                        status = @status
                    WHERE id = @id
                    RETURNING id, ticket_id, user_id, booking_time, status";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new BookingDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDateTime(3),
                            (BookingStatusEnum)reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", bookingDb.Id),
                        new NpgsqlParameter("ticketId", bookingDb.TicketId),
                        new NpgsqlParameter("userId", bookingDb.UserId),
                        new NpgsqlParameter("bookingTime", bookingDb.BookingTime),
                        new NpgsqlParameter("status", (int)bookingDb.Status)
                    );

                    _logger.LogTrace("Booking with id {Id} updated successfully", booking.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Booking with id {Id} not found for update", booking.Id);
                    throw new KeyNotFoundException($"Booking with id {booking.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with id {Id}", booking.Id);
            throw new BookingRepositoryException($"Failed to update booking with id {booking.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM booking WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed booking with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table booking");
            throw new PermissionDeniedRepositoryException(
                "Access denied to booking table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing booking with id {Id}", id);
            throw new BookingRepositoryException($"Failed to remove booking with id {id}", ex);
        }
    }
}
