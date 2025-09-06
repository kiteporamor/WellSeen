using Domain.Models;
using Domain.Interfaces.Repositories;
using Npgsql;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace DataAccess.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly ILogger<SessionRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public SessionRepository(
        ILogger<SessionRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Session> AddAsync(Session session)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = @"
                    INSERT INTO session (id, movie_id, hall_id, start_time)
                    VALUES (@id, @movieId, @hallId, @startTime)
                    RETURNING id, movie_id, hall_id, start_time";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new SessionDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3)
                    ).ToDomain(),
                    new NpgsqlParameter("id", session.Id),
                    new NpgsqlParameter("movieId", session.MovieId),
                    new NpgsqlParameter("hallId", session.HallId),
                    new NpgsqlParameter("startTime", session.StartTime)
                );
            });

            _logger.LogTrace("Successfully added session with ID {SessionId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding session");
            throw new SessionRepositoryException("Failed to add session", ex);
        }
    }

    public async Task<Session?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, movie_id, hall_id, start_time
                    FROM session
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SessionDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDateTime(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Session with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Session with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session by id {Id}", id);
            throw new SessionRepositoryException($"Failed to get session by id {id}", ex);
        }
    }
    public async Task<IEnumerable<Session>> GetByMovieIdAsync(Guid movieId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, hall_id, movie_id, start_time
                    FROM session
                    WHERE movie_id = @movieId
                    ORDER BY start_time";

                var results = new List<Session>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("movieId", movieId));

                while (await reader.ReadAsync())
                {
                    var session = new SessionDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3));
                    results.Add(session.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} sessions for movie {MovieId}", results.Count, movieId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for movie {MovieId}", movieId);
            throw new SessionRepositoryException($"Failed to get sessions for movie {movieId}", ex);
        }
    }

    public async Task<IEnumerable<Session>> GetByHallIdAsync(Guid hallId)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, hall_id, movie_id, start_time
                    FROM session
                    WHERE hall_id = @hallId
                    ORDER BY start_time";

                var results = new List<Session>();
                await using var reader = await transaction.QueryMultipleAsync(
                    sql,
                    new NpgsqlParameter("hallId", hallId));

                while (await reader.ReadAsync())
                {
                    var session = new SessionDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3));
                    results.Add(session.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} sessions for hall {HallId}", results.Count, hallId);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for hall {HallId}", hallId);
            throw new SessionRepositoryException($"Failed to get sessions for hall {hallId}", ex);
        }
    }

    public async Task<IEnumerable<Session>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, hall_id, movie_id, start_time FROM session ORDER BY start_time";

                var results = new List<Session>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var session = new SessionDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetGuid(2),
                        reader.GetDateTime(3));
                    results.Add(session.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} sessions", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all sessions");
            throw new SessionRepositoryException("Failed to get all sessions", ex);
        }
    }

    public async Task<Session> UpdateAsync(Session session)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE session
                    SET 
                        movie_id = @movieId,
                        hall_id = @hallId,
                        start_time = @startTime
                    WHERE id = @id
                    RETURNING id, movie_id, hall_id, start_time";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new SessionDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDateTime(3)
                        ).ToDomain(),
                        new NpgsqlParameter("id", session.Id),
                        new NpgsqlParameter("movieId", session.MovieId),
                        new NpgsqlParameter("hallId", session.HallId),
                        new NpgsqlParameter("startTime", session.StartTime)
                    );

                    _logger.LogTrace("Session with id {Id} updated successfully", session.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Session with id {Id} not found for update", session.Id);
                    throw new KeyNotFoundException($"Session with id {session.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session with id {Id}", session.Id);
            throw new SessionRepositoryException($"Failed to update session with id {session.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM session WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed session with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing session with id {Id}", id);
            throw new SessionRepositoryException($"Failed to remove session with id {id}", ex);
        }
    }
    
    public async Task<IEnumerable<Session>> GetFilteredAsync(IEnumerable<Guid>? movieIds = null,
        IEnumerable<Guid>? hallIds = null, DateTime? date = null)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                var sql = new StringBuilder(@"
                SELECT id, movie_id, hall_id, start_time
                FROM session
                WHERE 1=1");
            
                var parameters = new List<NpgsqlParameter>();

                if (movieIds?.Any() == true)
                {
                    sql.Append(" AND movie_id = ANY(@movieIds)");
                    parameters.Add(new NpgsqlParameter("movieIds", movieIds));
                }

                if (hallIds?.Any() == true)
                {
                    sql.Append(" AND hall_id = ANY(@hallIds)");
                    parameters.Add(new NpgsqlParameter("hallIds", hallIds));
                }

                if (date.HasValue)
                {
                    sql.Append(" AND DATE(start_time) = DATE(@date)");
                    parameters.Add(new NpgsqlParameter("date", date.Value));
                }

                var results = new List<Session>();
                await using var reader = await transaction.QueryMultipleAsync(sql.ToString(), parameters.ToArray());

                while (await reader.ReadAsync())
                {
                    results.Add(new SessionDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetGuid(2),
                            reader.GetDateTime(3))
                        .ToDomain());
                }

                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table session");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering sessions");
            throw new SessionRepositoryException("Failed to filter sessions", ex);
        }
    }
}
