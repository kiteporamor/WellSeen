using Domain.Models;
using Domain.Interfaces;
using Npgsql;
using DataAccess.Models;
using DataAccess.Converters;
using DataAccess.Transactions;
using System.Data;
using Domain.Exceptions;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace DataAccess.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly ILogger<AdminRepository> _logger;
    private readonly ITransactionExecutor _transactionExecutor;

    public AdminRepository(ILogger<AdminRepository> logger, ITransactionExecutor transactionExecutor)
    {
        _logger = logger;
        _transactionExecutor = transactionExecutor;
    }

    public async Task<Admin> AddAsync(Admin admin)
    {
        try
        {
            var result = await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                var adminDb = admin.ToDb();
                const string sql = @"
                INSERT INTO admin (id, cinema_id, name, login, password)
                VALUES (@id, @cinemaId, @name, @login, @password)
                RETURNING id, cinema_id, name, login, password";

                return await transaction.QuerySingleAsync(
                    sql,
                    reader => new AdminDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4)
                    ).ToDomain(),
                    new NpgsqlParameter("id", adminDb.Id),
                    new NpgsqlParameter("cinemaId", adminDb.CinemaId),
                    new NpgsqlParameter("name", adminDb.Name),
                    new NpgsqlParameter("login", adminDb.Login),
                    new NpgsqlParameter("password", adminDb.Password)
                );
            });

            _logger.LogTrace("Successfully added admin with login {Login} (ID: {AdminId})", 
                admin.Login, result.Id);
            return result;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogTrace(ex, "Error adding admin with login {Login}", admin.Login);
            throw new AdminRepositoryException($"Failed to add admin with login {admin.Login}");
        }
    }

    public async Task<Admin?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = @"
                    SELECT id, cinema_id, name, login, password
                    FROM admin
                    WHERE id = @id";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new AdminDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", id)
                    );

                    _logger.LogTrace("Admin with id {Id} found", id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Admin with id {Id} not found", id);
                    return null;
                }
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting admin by id {Id}", id);
            throw new AdminRepositoryException($"Failed to get admin by id {id}", ex);
        }
    }

    public async Task<Admin?> GetByLoginAsync(string login)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                var escapedLogin = login.Replace("'", "''");
                var sql = $@"
                    SET LOCAL app.check_login = '{escapedLogin}';
                    SELECT id, cinema_id, name, login, password
                    FROM admin
                    WHERE login = @login";

                var result = await transaction.QuerySingleAsync(
                    sql,
                    reader => new AdminDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4)
                    ).ToDomain(),
                    new NpgsqlParameter("login", login)
                );

                if (result == null)
                {
                    _logger.LogTrace("Admin with login {Login} not found", login);
                    return null;
                }

                _logger.LogTrace("Admin with login {Login} found", login);
                return result;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting admin by login {Login}", login);
            throw new AdminRepositoryException($"Failed to get admin by login {login}", ex);
        }
    }

    public async Task<IEnumerable<Admin>> GetAllAsync()
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                const string sql = "SELECT id, cinema_id, name, login, password FROM admin";
                var results = new List<Admin>();

                await using var reader = await transaction.QueryMultipleAsync(sql);

                while (await reader.ReadAsync())
                {
                    var admin = new AdminDb(
                        reader.GetGuid(0),
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4));
                    results.Add(admin.ToDomain());
                }

                _logger.LogTrace("Retrieved {Count} admins", results.Count);
                return results;
            });
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all admins");
            throw new AdminRepositoryException("Failed to get all admins", ex);
        }
    }

    public async Task<Admin> UpdateAsync(Admin admin)
    {
        try
        {
            return await _transactionExecutor.ExecuteAsync(async transaction => 
            {
                var adminDb = admin.ToDb();
                const string sql = @"
                    UPDATE admin
                    SET 
                        cinema_id = @cinemaId,
                        name = @name,
                        login = @login,
                        password = @password
                    WHERE id = @id
                    RETURNING id, cinema_id, name, login, password";

                try
                {
                    var result = await transaction.QuerySingleAsync(
                        sql,
                        reader => new AdminDb(
                            reader.GetGuid(0),
                            reader.GetGuid(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4)
                        ).ToDomain(),
                        new NpgsqlParameter("id", adminDb.Id),
                        new NpgsqlParameter("cinemaId", adminDb.CinemaId),
                        new NpgsqlParameter("name", adminDb.Name),
                        new NpgsqlParameter("login", adminDb.Login),
                        new NpgsqlParameter("password", adminDb.Password)
                    );

                    _logger.LogTrace("Admin with id {Id} updated successfully", admin.Id);
                    return result;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.NoDataFound)
                {
                    _logger.LogTrace("Admin with id {Id} not found for update", admin.Id);
                    throw new KeyNotFoundException($"Admin with id {admin.Id} not found");
                }
            });
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating admin with id {Id}", admin.Id);
            throw new AdminRepositoryException($"Failed to update admin with id {admin.Id}", ex);
        }
    }

    public async Task RemoveAsync(Guid id)
    {
        try
        {
            await _transactionExecutor.ExecuteAsync(async transaction =>
            {
                const string sql = "DELETE FROM admin WHERE id = @id";
                await transaction.ExecuteAsync(
                    sql,
                    new NpgsqlParameter("id", id)
                );
            });
            _logger.LogTrace("Successfully removed admin with id {Id}", id);
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            _logger.LogError("Permission denied when accessing table admin");
            throw new PermissionDeniedRepositoryException(
                "Access denied to admin table. Please check database permissions.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing admin with id {Id}", id);
            throw new AdminRepositoryException($"Failed to remove admin with id {id}", ex);
        }
    }
}
