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

public class UserRepository : IUserRepository
{
    private readonly ILogger<UserRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public UserRepository(
        ILogger<UserRepository> logger,
        ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<User> AddAsync(User user)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = $@"
                    INSERT INTO ""user"" (id, name, birthday, login, password, bonus_points)
                    VALUES (@id, @name, @birthday, @login, @password, @bonus_points)
                    RETURNING id, name, birthday, login, password, bonus_points";
                
                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new UserDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetDateTime(2),
                        reader.GetString(3),
                        reader.GetString(4),
                        reader.GetDouble(5)
                    ).ToDomain(),
                    new NpgsqlParameter("id", user.Id),
                    new NpgsqlParameter("name", user.Name),
                    new NpgsqlParameter("birthday", user.Birthday.Date),
                    new NpgsqlParameter("login", user.Login),
                    new NpgsqlParameter("password", user.Password),
                    new NpgsqlParameter("bonus_points", user.BonusPoints)
                );
            });

            _logger.LogTrace("Successfully added user with ID {UserId}", result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding user");
            throw new UserRepositoryException("Failed to add user", ex);
        }
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, name, birthday, login, password, bonus_points
                    FROM ""user""
                    WHERE id = @id";
                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new UserDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetDateTime(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDouble(5)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("User with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("User with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id {Id}", id);
            throw new UserRepositoryException($"Failed to get user by id {id}", ex);
        }
    }

    public async Task<User?> GetByLoginAsync(string login)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                var escapedLogin = login.Replace("'", "''");
                var sql = $@"
                    SET LOCAL app.check_login = '{escapedLogin}';
                    SELECT id, name, birthday, login, password, bonus_points
                    FROM ""user""
                    WHERE login = @login;
                ";
                
                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new UserDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetDateTime(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDouble(5)
                        ).ToDomain(),
                        new NpgsqlParameter("login", login)
                    );

                    _logger.LogTrace("User with login {Login} found", login);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("User with login {Login} not found", login);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by login {Login}", login);
            throw new UserRepositoryException($"Failed to get user by login {login}", ex);
        }
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, name, birthday, login, password, bonus_points FROM \"user\"";

                var results = new List<User>();
                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var user = new UserDb(
                        reader.GetGuid(0),
                        reader.GetString(1),
                        reader.GetDateTime(2),
                        reader.GetString(3),
                        reader.GetString(4),
                        reader.GetDouble(5));
                    results.Add(user.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} users", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            throw new UserRepositoryException("Failed to get all users", ex);
        }
    }

    public async Task<User> UpdateAsync(User user)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    UPDATE ""user""
                    SET 
                        name = @name,
                        birthday = @birthday,
                        login = @login,
                        password = @password,
                        bonus_points = @bonus_points
                    WHERE id = @id
                    RETURNING id, name, birthday, login, password, bonus_points";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new UserDb(
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetDateTime(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDouble(5)
                        ).ToDomain(),
                        new NpgsqlParameter("id", user.Id),
                        new NpgsqlParameter("name", user.Name),
                        new NpgsqlParameter("birthday", user.Birthday.Date),
                        new NpgsqlParameter("login", user.Login),
                        new NpgsqlParameter("password", user.Password),
                        new NpgsqlParameter("bonus_points", user.BonusPoints)
                    );

                    _logger.LogTrace("User with id {Id} updated successfully", user.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("User with id {Id} not found for update", user.Id);
                    throw new KeyNotFoundException($"User with id {user.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with id {Id}", user.Id);
            throw new UserRepositoryException($"Failed to update user with id {user.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM \"user\" WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed user with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table user");
            throw new PermissionDeniedRepositoryException(
                "Access denied to session user. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing user with id {Id}", id);
            throw new UserRepositoryException($"Failed to remove user with id {id}", ex);
        }
    }
}
