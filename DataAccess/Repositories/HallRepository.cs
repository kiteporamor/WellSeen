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

public class HallRepository : IHallRepository
{
    private readonly ILogger<HallRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public HallRepository(
        ILogger<HallRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Hall> AddAsync(Hall hall)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO hall (id, cinema_id, title, row_amount, row_length)
                    VALUES (@id, @cinemaId, @title, @row_amount, @row_length)
                    RETURNING id, cinema_id, title, row_amount, row_lengt";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new HallDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetInt32(3),
                        reader.GetInt32(4)
                    ).ToDomain(),
                    new NpgsqlParameter("id", hall.Id),
                    new NpgsqlParameter("cinemaId", hall.CinemaId),
                    new NpgsqlParameter("title", hall.Title),
                    new NpgsqlParameter("rowAmount", hall.RowAmount),
                    new NpgsqlParameter("rowLength", hall.RowLength)
                );
            });

            _logger.LogTrace("Successfully added hall with ID {HallId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding hall");
            throw new HallRepositoryException("Failed to add hall", ex);
        }
    }

    public async Task<Hall?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, cinema_id, title, row_amount, row_length
                    FROM hall
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new HallDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetString(2),
                            reader.GetInt32(3),
                            reader.GetInt32(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Hall with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Hall with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hall by id {Id}", id);
            throw new HallRepositoryException($"Failed to get hall by id {id}", ex);
        }
    }

    public async Task<IEnumerable<Hall>> GetByCinemaIdAsync(Guid cinemaId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, cinema_id, title, row_amount, row_length
                    FROM hall
                    WHERE cinema_id = @cinemaId";

                var results = new List<Hall>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("cinemaId", cinemaId));

                while (await reader.ReadAsync())
                {
                    var hall = new HallDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetInt32(3),
                        reader.GetInt32(5));
                    results.Add(hall.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} halls for cinema {CinemaId}", results.Count, cinemaId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting halls for cinema {CinemaId}", cinemaId);
            throw new HallRepositoryException($"Failed to get halls for cinema {cinemaId}", ex);
        }
    }

    public async Task<IEnumerable<Hall>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, cinema_id, title, row_amount, row_length FROM hall";

                var results = new List<Hall>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var hall = new HallDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetInt32(3),
                        reader.GetInt32(4));
                    results.Add(hall.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} halls", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all halls");
            throw new HallRepositoryException("Failed to get all halls", ex);
        }
    }

    public async Task<Hall> UpdateAsync(Hall hall)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE hall
                    SET 
                        cinema_id = @cinemaId,
                        title = @title,
                        row_amount = @rowAmount,
                        row_length = @rowLength
                    WHERE id = @id
                    RETURNING id, cinema_id, title, row_amount, row_length";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new HallDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetString(2),
                            reader.GetInt32(3),
                            reader.GetInt32(4)).ToDomain(),
                        new NpgsqlParameter("id", hall.Id),
                        new NpgsqlParameter("cinemaId", hall.CinemaId),
                        new NpgsqlParameter("title", hall.Title),
                        new NpgsqlParameter("rowAmount", hall.RowLength),
                        new NpgsqlParameter("rowLength", hall.RowLength)
                    );

                    _logger.LogTrace("Hall with id {Id} updated successfully", hall.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Hall with id {Id} not found for update", hall.Id);
                    throw new KeyNotFoundException($"Hall with id {hall.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating hall with id {Id}", hall.Id);
            throw new HallRepositoryException($"Failed to update hall with id {hall.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM hall WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed hall with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table hall");
            throw new PermissionDeniedRepositoryException(
                "Access denied to hall table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing hall with id {Id}", id);
            throw new HallRepositoryException($"Failed to remove hall with id {id}", ex);
        }
    }
}
