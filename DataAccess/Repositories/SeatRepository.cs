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

namespace DataAccess.Repositories;

public class SeatRepository : ISeatRepository
{
    private readonly ILogger<SeatRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public SeatRepository(
        ILogger<SeatRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Seat> AddAsync(Seat seat)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO seat (id, hall_id, row_number, seat_number)
                    VALUES (@id, @hallId, @rowNumber, @seatNumber)
                    RETURNING id, hall_id, row_number, seat_number";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new SeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetInt32(2),
                        reader.GetInt32(3)
                    ).ToDomain(),
                    new NpgsqlParameter("id", seat.Id),
                    new NpgsqlParameter("hallId", seat.HallId),
                    new NpgsqlParameter("rowNumber", seat.RowNumber),
                    new NpgsqlParameter("seatNumber", seat.SeatNumber)
                );
            });

            _logger.LogTrace("Successfully added seat with ID {SeatId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding seat");
            throw new SeatRepositoryException("Failed to add seat", ex);
        }
    }

    public async Task<Seat?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, hall_id, row_number, seat_number
                    FROM seat
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SeatDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Seat with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Seat with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seat by id {Id}", id);
            throw new SeatRepositoryException($"Failed to get seat by id {id}", ex);
        }
    }

    public async Task<IEnumerable<Seat>> GetByHallIdAsync(Guid hallId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, hall_id, row_number, seat_number
                    FROM seat
                    WHERE hall_id = @hallId
                    ORDER BY row_number, seat_number";

                var results = new List<Seat>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("hallId", hallId));

                while (await reader.ReadAsync())
                {
                    var seat = new SeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetInt32(2),
                        reader.GetInt32(3));
                    results.Add(seat.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} seats for hall {HallId}", results.Count, hallId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seats for hall {HallId}", hallId);
            throw new SeatRepositoryException($"Failed to get seats for hall {hallId}", ex);
        }
    }

    public async Task<IEnumerable<Seat>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, hall_id, row_number, seat_number FROM seat";

                var results = new List<Seat>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var seat = new SeatDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetInt32(2),
                        reader.GetInt32(3));
                    results.Add(seat.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} seats", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all seats");
            throw new SeatRepositoryException("Failed to get all seats", ex);
        }
    }

    public async Task<Seat> UpdateAsync(Seat seat)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE seat
                    SET 
                        hall_id = @hallId,
                        row_number = @rowNumber,
                        seat_number = @seatNumber
                    WHERE id = @id
                    RETURNING id, hall_id, row_number, seat_number";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SeatDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", seat.Id),
                        new NpgsqlParameter("hallId", seat.HallId),
                        new NpgsqlParameter("rowNumber", seat.RowNumber),
                        new NpgsqlParameter("seatNumber", seat.SeatNumber)
                    );

                    _logger.LogTrace("Seat with id {Id} updated successfully", seat.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Seat with id {Id} not found for update", seat.Id);
                    throw new KeyNotFoundException($"Seat with id {seat.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating seat with id {Id}", seat.Id);
            throw new SeatRepositoryException($"Failed to update seat with id {seat.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM seat WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed seat with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table seat");
            throw new PermissionDeniedRepositoryException(
                "Access denied to seat table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing seat with id {Id}", id);
            throw new SeatRepositoryException($"Failed to remove seat with id {id}", ex);
        }
    }
}
