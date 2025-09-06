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

public class CinemaRepository : ICinemaRepository
{
    private readonly ILogger<CinemaRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public CinemaRepository(
        ILogger<CinemaRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Cinema> AddAsync(Cinema cinema)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO cinema (id, title, address)
                    VALUES (@id, @title, @address)
                    RETURNING id, title, address";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new CinemaDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetString(2)
                    ).ToDomain(),
                    new NpgsqlParameter("id", cinema.Id),
                    new NpgsqlParameter("title", cinema.Title),
                    new NpgsqlParameter("address", cinema.Address)
                );
            });

            _logger.LogTrace("Successfully added cinema with ID {CinemaId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table cinema");
            throw new PermissionDeniedRepositoryException(
                "Access denied to cinema table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding cinema");
            throw new CinemaRepositoryException("Failed to add cinema", ex);
        }
    }

    public async Task<Cinema?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, title, address
                    FROM cinema
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new CinemaDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Cinema with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Cinema with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table cinema");
            throw new PermissionDeniedRepositoryException(
                "Access denied to cinema table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cinema by id {Id}", id);
            throw new CinemaRepositoryException($"Failed to get cinema by id {id}", ex);
        }
    }

    public async Task<IEnumerable<Cinema>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, title, address FROM cinema";

                var results = new List<Cinema>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var cinema = new CinemaDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetString(2));
                    results.Add(cinema.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} cinemas", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table cinema");
            throw new PermissionDeniedRepositoryException(
                "Access denied to cinema table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all cinemas");
            throw new CinemaRepositoryException("Failed to get all cinemas", ex);
        }
    }

    public async Task<Cinema> UpdateAsync(Cinema cinema)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE cinema
                    SET 
                        title = @title,
                        address = @address
                    WHERE id = @id
                    RETURNING id, title, address";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new CinemaDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2)
                        ).ToDomain(),
                        new NpgsqlParameter("id", cinema.Id),
                        new NpgsqlParameter("title", cinema.Title),
                        new NpgsqlParameter("address", cinema.Address)
                    );

                    _logger.LogTrace("Cinema with id {Id} updated successfully", cinema.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Cinema with id {Id} not found for update", cinema.Id);
                    throw new KeyNotFoundException($"Cinema with id {cinema.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table cinema");
            throw new PermissionDeniedRepositoryException(
                "Access denied to cinema table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cinema with id {Id}", cinema.Id);
            throw new CinemaRepositoryException($"Failed to update cinema with id {cinema.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM cinema WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed cinema with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table cinema");
            throw new PermissionDeniedRepositoryException
                ("Access denied to cinema table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cinema with id {Id}", id);
            throw new CinemaRepositoryException($"Failed to remove cinema with id {id}", ex);
        }
    }
}