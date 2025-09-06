using System.Reflection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace DataAccess;

public interface IDatabaseInitializer
{
    Task InitializeAsync();
}

public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly Assembly _assembly;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IDbConnectionFactory connectionFactory, ILogger<DatabaseInitializer> logger)
    {
        _connectionFactory = connectionFactory;
        _assembly = Assembly.GetExecutingAssembly();
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        _logger.LogTrace("Starting database initialization");

        try
        {
            var checkDbSql = GetEmbeddedSql("check_db_exists.sql");
            var createDbSql = GetEmbeddedSql("create_db.sql");
            var createTablesSql = GetEmbeddedSql("create_tables.sql");
            var createRolesSql = GetEmbeddedSql("role_model.sql");
            
            var createCalcTicketPriceProcSql = GetEmbeddedSql("calc_ticket_price_proc.sql");
            var createBookTicketProcSql = GetEmbeddedSql("book_ticket_proc.sql");
            
            var createCalcTicketDiscountFuncSql = GetEmbeddedSql("calc_ticket_discount_func.sql");
            var createCheckAvailabilityFuncSql = GetEmbeddedSql("check_seat_availability_func.sql");
            var getBookingDetailsFuncSql = GetEmbeddedSql("get_booking_details_func.sql");
            var updateUserBonusFuncSql = GetEmbeddedSql("update_user_bonuses_func.sql");
            
            var createCrossBookingStatusTrigSql = GetEmbeddedSql("check_bookings_overlaps_trig.sql");
            var checkHallAvailabilityTrigSql = GetEmbeddedSql("check_hall_availability.sql");
            var generateSessionDataTrigSql = GetEmbeddedSql("generate_session_data_trig.sql");
            var logBookingChangesTrigSql = GetEmbeddedSql("log_booking_changes_trig.sql");
            var createExpiredBookingStatusTrigSql = GetEmbeddedSql("session_time_update_trig.sql");
            var updateTicketBookingStatusTrigsSql = GetEmbeddedSql("update_booking_statuses_trigs.sql");

            _logger.LogTrace("Checking if database exists");
            await using (var adminConnection = await _connectionFactory.CreateConnectionAsync("Postgres"))
            {
                var exists = await new NpgsqlCommand(checkDbSql, adminConnection)
                    .ExecuteScalarAsync();

                if (exists == null)
                {
                    _logger.LogTrace("Database doesn't exist, creating new database");
                    await new NpgsqlCommand(createDbSql, adminConnection)
                        .ExecuteNonQueryAsync();
                }
                else
                {
                    _logger.LogTrace("Database already exists");
                }
            }
            
            _logger.LogTrace("Creating database tables");
            await using var connection = await _connectionFactory.CreateConnectionAsync("WellSeen");
            await new NpgsqlCommand(createTablesSql, connection).ExecuteNonQueryAsync();
            
            _logger.LogTrace("Adding role model");
            await new NpgsqlCommand(createRolesSql, connection).ExecuteNonQueryAsync();
            
            _logger.LogTrace("Creating database procedures");
            await new NpgsqlCommand(createCalcTicketPriceProcSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(createBookTicketProcSql, connection).ExecuteNonQueryAsync();
            
            _logger.LogTrace("Creating database functions");
            await new NpgsqlCommand(createCrossBookingStatusTrigSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(createCalcTicketDiscountFuncSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(updateUserBonusFuncSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(getBookingDetailsFuncSql, connection).ExecuteNonQueryAsync();
            
            _logger.LogTrace("Creating database triggers");
            await new NpgsqlCommand(createCheckAvailabilityFuncSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(createExpiredBookingStatusTrigSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(checkHallAvailabilityTrigSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(generateSessionDataTrigSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(logBookingChangesTrigSql, connection).ExecuteNonQueryAsync();
            await new NpgsqlCommand(updateTicketBookingStatusTrigsSql, connection).ExecuteNonQueryAsync();

            _logger.LogTrace("Database initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database initialization failed");
            throw;
        }
    }

    private string GetEmbeddedSql(string fileName)
    {
        var resourceName = _assembly.GetManifestResourceNames()
            .FirstOrDefault(x => x.EndsWith(fileName));

        if (resourceName == null)
        {
            _logger.LogError("Embedded SQL file '{FileName}' not found", fileName);
            throw new FileNotFoundException($"Embedded SQL file '{fileName}' not found");
        }

        using var stream = _assembly.GetManifestResourceStream(resourceName);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

