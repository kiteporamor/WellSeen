using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace DataAccess;

/// <summary>
/// Базовый интерфейс для создания подключений
/// </summary>
public interface IDbConnectionFactory
{
    Task<NpgsqlConnection> CreateConnectionAsync(string databaseName = null);
}

public class NpgsqlConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<NpgsqlConnectionFactory> _logger;

    public NpgsqlConnectionFactory(IConfiguration configuration, ILogger<NpgsqlConnectionFactory> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<NpgsqlConnection> CreateConnectionAsync(string databaseName = null)
    {
        var connectionString = _configuration.GetConnectionString(databaseName);
        var connection = new NpgsqlConnection(connectionString);
        
        try
        {
            _logger.LogDebug("Opening database connection");
            await connection.OpenAsync();
            _logger.LogInformation("DB connection opened");
            return connection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create database connection");
            await connection.DisposeAsync();
            throw;
        }
    }
}
