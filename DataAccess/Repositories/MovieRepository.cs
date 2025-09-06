using Domain.Models;
using Domain.Interfaces.Repositories;
using Npgsql;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace DataAccess.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly ILogger<MovieRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public MovieRepository(
        ILogger<MovieRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Movie> AddAsync(Movie movie)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration)
                    VALUES (@id, @title, @director, @rating, @age_limit, @genre, @description, @duration)
                    RETURNING id, title, director, rating, age_limit, genre, description, duration";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new MovieDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetDouble(3),
                        (AgeLimitEnum)reader.GetInt32(4),
                        reader.GetString(5),
                        reader.GetString(6),
                        reader.GetInt32(7)
                    ).ToDomain(),
                    new NpgsqlParameter("id", movie.Id),
                    new NpgsqlParameter("title", movie.Title),
                    new NpgsqlParameter("director", movie.Director),
                    new NpgsqlParameter("rating", movie.Rating),
                    new NpgsqlParameter("age_limit", (int)movie.AgeLimit),
                    new NpgsqlParameter("genre", movie.Genre),
                    new NpgsqlParameter("description", movie.Description),
                    new NpgsqlParameter("duration", movie.Duration)
                );
            });

            _logger.LogTrace("Successfully added movie with ID {MovieId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding movie");
            throw new MovieRepositoryException("Failed to add movie", ex);
        }
    }

    public async Task<Movie?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, title, director, rating, age_limit, genre, description, duration
                    FROM movie
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new MovieDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetDouble(3),
                            (AgeLimitEnum)reader.GetInt32(4),
                            reader.GetString(5),
                            reader.GetString(6),
                            reader.GetInt32(7)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Movie with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Movie with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie by id {Id}", id);
            throw new MovieRepositoryException($"Failed to get movie by id {id}", ex);
        }
    }

    public async Task<IEnumerable<Movie>> GetByGenreAsync(string genre)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, title, director, rating, age_limit, genre, description, duration
                    FROM movie
                    WHERE genre = @genre";

                var results = new List<Movie>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("genre", genre));

                while (await reader.ReadAsync())
                {
                    var movie = new MovieDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetDouble(3),
                        (AgeLimitEnum)reader.GetInt32(4),
                        reader.GetString(5),
                        reader.GetString(6),
                        reader.GetInt32(7));
                    results.Add(movie.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} movies for genre {Genre}", results.Count, genre);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movies for genre {Genre}", genre);
            throw new MovieRepositoryException($"Failed to get movies for genre {genre}", ex);
        }
    }

    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, title, director, rating, age_limit, genre, description, duration " +
                                   "FROM movie";

                var results = new List<Movie>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var movie = new MovieDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetDouble(3),
                        (AgeLimitEnum)reader.GetInt32(4),
                        reader.GetString(5),
                        reader.GetString(6),
                        reader.GetInt32(7));
                    results.Add(movie.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} movies", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all movies");
            throw new MovieRepositoryException("Failed to get all movies", ex);
        }
    }

    public async Task<Movie> UpdateAsync(Movie movie)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE movie
                    SET 
                        title = @title,
                        director = @director,
                        rating = @rating,
                        age_limit = @age_limit,
                        genre = @genre,
                        description = @description,
                        duration = @duration
                    WHERE id = @id
                    RETURNING id, title, director, rating, age_limit, genre, description, duration";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new MovieDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetDouble(3),
                            (AgeLimitEnum)reader.GetInt32(4),
                            reader.GetString(5),
                            reader.GetString(6),
                            reader.GetInt32(7)
                        ).ToDomain(),
                        new NpgsqlParameter("id", movie.Id),
                        new NpgsqlParameter("title", movie.Title),
                        new NpgsqlParameter("director", movie.Director),
                        new NpgsqlParameter("rating", movie.Rating),
                        new NpgsqlParameter("age_limit", (int)movie.AgeLimit),
                        new NpgsqlParameter("genre", movie.Genre),
                        new NpgsqlParameter("description", movie.Description),
                        new NpgsqlParameter("duration", movie.Duration)
                    );

                    _logger.LogTrace("Movie with id {Id} updated successfully", movie.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Movie with id {Id} not found for update", movie.Id);
                    throw new KeyNotFoundException($"Movie with id {movie.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating movie with id {Id}", movie.Id);
            throw new MovieRepositoryException($"Failed to update movie with id {movie.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM movie WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed movie with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table movie");
            throw new PermissionDeniedRepositoryException(
                "Access denied to movie table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing movie with id {Id}", id);
            throw new MovieRepositoryException($"Failed to remove movie with id {id}", ex);
        }
    }
}
