using DataAccess.Models;
using DataAccess.Transactions;
using Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess;

public static class DataBaseExtension
{
    public static void AddDataBaseServices(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, NpgsqlConnectionFactory>();
        services.AddHttpContextAccessor();
        services.AddTransient<ITransactionExecutor, TransactionsExecutor>();
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddRepositories();
    }
}
