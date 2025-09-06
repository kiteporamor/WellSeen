using Npgsql;
using System.Data;

namespace DataAccess.Transactions;

public sealed class TransactionContext : IAsyncDisposable
{
    public NpgsqlTransaction Transaction { get; }
    private readonly NpgsqlConnection _connection;
    private bool _disposed;

    internal TransactionContext(NpgsqlConnection connection)
    {
        _connection = connection;
        Transaction = connection.BeginTransaction();
    }

    /// <summary>
    /// Выполняет запрос с возвратом одной записи
    /// </summary>
    public async Task<T> QuerySingleAsync<T>(string sql, Func<NpgsqlDataReader, T> mapper,
        params NpgsqlParameter[] parameters)
    {
        await using var cmd = CreateCommand(sql, parameters);
        await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
    
        return await reader.ReadAsync() ? mapper(reader) : default;
    }
    
    /// <summary>
    /// Выполняет запрос с множественными результатами
    /// </summary>
    public async Task<NpgsqlDataReader> QueryMultipleAsync(string sql, params NpgsqlParameter[] parameters)
    {
        var cmd = CreateCommand(sql, parameters);
        return await cmd.ExecuteReaderAsync();
    }

    /// <summary>
    /// Выполняет запрос без возврата данных
    /// </summary>
    public async Task ExecuteAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using var cmd = CreateCommand(sql, parameters);
        await cmd.ExecuteNonQueryAsync();
    }

    private NpgsqlCommand CreateCommand(string sql, NpgsqlParameter[] parameters)
    {
        var cmd = new NpgsqlCommand(sql, _connection, Transaction);
        cmd.Parameters.AddRange(parameters);
        return cmd;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        await Transaction.DisposeAsync();
        await _connection.DisposeAsync();
    }
}