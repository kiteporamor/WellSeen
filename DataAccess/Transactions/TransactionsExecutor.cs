using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Npgsql;

namespace DataAccess.Transactions;

/// <summary>
/// Интерфейс для работы с транзакциями
/// </summary>
public interface ITransactionExecutor
{
    Task ExecuteAsync(Func<TransactionContext, Task> operation, string? userId = null, string? userRole = null);
    Task<T> ExecuteAsync<T>(Func<TransactionContext, Task<T>> operation, string? userId = null, string? userRole = null);
}

public class TransactionsExecutor : ITransactionExecutor
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TransactionsExecutor> _logger;
    private readonly string _dbName;

    public TransactionsExecutor(IConfiguration configuration, IDbConnectionFactory connectionFactory, 
        ILogger<TransactionsExecutor> logger, IHttpContextAccessor httpContextAccessor)
    {
        _connectionFactory = connectionFactory;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _dbName = configuration.GetValue<string>("DatabaseSettings:DbName");
    }

    public async Task ExecuteAsync(Func<TransactionContext, Task> operation, string? userId = null,
        string? userRole = null)
    {
        userId ??= _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;
        userRole ??= _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value ?? "visitor";
        
        var connection = await _connectionFactory.CreateConnectionAsync(_dbName);
        await using var context = new TransactionContext(connection);
        
        try
        {
            await SetDatabaseContext(connection, userId, userRole);
            
            await operation(context);
            await context.Transaction.CommitAsync();
        }
        catch
        {
            await context.Transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<T> ExecuteAsync<T>(Func<TransactionContext, Task<T>> operation, string? userId = null, 
        string? userRole = null)
    {
        userId ??= _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? _httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        userRole ??= _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value ?? "visitor";


        var connection = await _connectionFactory.CreateConnectionAsync(_dbName);
        await using var context = new TransactionContext(connection);
        
        try
        {
            _logger.LogInformation("Id {UserId}, Role; {UserRole}", userId, userRole);
            await SetDatabaseContext(connection, userId, userRole);
            
            var result = await operation(context);
            await context.Transaction.CommitAsync();
            return result;
        }
        catch
        {
            await context.Transaction.RollbackAsync();
            throw;
        }
    }

    public Task SetDatabaseContext(NpgsqlConnection connection, string? userId, string? userRole)
    {
        var sb = new StringBuilder();
    
        if (!string.IsNullOrEmpty(userId))
            sb.AppendLine($"SET LOCAL app.user_id = '{userId}';");
    
        var role = string.IsNullOrEmpty(userRole) ? "visitor" : userRole;
        sb.AppendLine($"SET LOCAL app.user_role = '{role}';");
        sb.AppendLine($"SET LOCAL ROLE \"{role}\";");
    
        var commandText = sb.ToString();
    
        _logger.LogInformation("SetDatabaseContext: Id: {Id}, Role: {Role}", userId, role);
        using var cmd = new NpgsqlCommand(commandText, connection);
        return cmd.ExecuteNonQueryAsync();
    }
}
