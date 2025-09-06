using System.Reflection;
using Npgsql;
using Xunit;

public class TestDatabaseFixture : IAsyncLifetime
{
    private readonly string _testDbName = $"test_db_{Guid.NewGuid().ToString("N")}";
    private readonly string _connectionString;
    
    public string TestConnectionString { get; }

    public TestDatabaseFixture()
    {
        _connectionString = "Host=localhost;Database=postgres;Username=postgres;Password=postgres";
        TestConnectionString = $"Host=localhost;Database={_testDbName};Username=postgres;Password=postgres";
    }

    public async Task InitializeAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        
        await using (var cmd = new NpgsqlCommand($"CREATE DATABASE {_testDbName}", connection))
        {
            await cmd.ExecuteNonQueryAsync();
        }
        
        using var testConnection = new NpgsqlConnection(TestConnectionString);
        await testConnection.OpenAsync();
        
        var assembly = Assembly.GetExecutingAssembly();
        await ExecuteSqlScript(testConnection, "create_tables.sql", assembly);
        await ExecuteSqlScript(testConnection, "calc_ticket_discount_func.sql", assembly);
        await ExecuteSqlScript(testConnection, "check_seat_availability_func.sql", assembly);
        await ExecuteSqlScript(testConnection, "update_user_bonuses_func.sql", assembly);
        await ExecuteSqlScript(testConnection, "book_ticket_proc.sql", assembly);
        await ExecuteSqlScript(testConnection, "calc_ticket_price_proc.sql", assembly);
        await ExecuteSqlScript(testConnection, "check_bookings_overlaps_trig.sql", assembly);
        await ExecuteSqlScript(testConnection, "log_booking_changes_trig.sql", assembly);
        await ExecuteSqlScript(testConnection, "session_time_update_trig.sql", assembly);
        await ExecuteSqlScript(testConnection, "update_booking_statuses_trigs.sql", assembly);
        
        await InsertTestData(testConnection);
    }

    public async Task DisposeAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        
        await using (var cmd = new NpgsqlCommand(
            $"SELECT pg_terminate_backend(pg_stat_activity.pid) " +
            $"FROM pg_stat_activity " +
            $"WHERE pg_stat_activity.datname = '{_testDbName}' " +
            $"AND pid <> pg_backend_pid()", connection))
        {
            await cmd.ExecuteNonQueryAsync();
        }
        
        await using (var cmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS {_testDbName}", connection))
        {
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private async Task ExecuteSqlScript(NpgsqlConnection connection, string fileName, Assembly assembly)
    {
        var resourceName = assembly.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith(fileName));
        if (resourceName == null) throw new FileNotFoundException($"Embedded SQL file '{fileName}' not found");

        using var stream = assembly.GetManifestResourceStream(resourceName);
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        
        await using var cmd = new NpgsqlCommand(sql, connection);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task InsertTestData(NpgsqlConnection connection)
    {
        var testDataSql = @"
            -- Пользователь
            INSERT INTO ""user"" (id, name, birthday, login, password) 
            VALUES ('11111111-1111-1111-1111-111111111111', 'Test User', '2000-01-01', 'testuser', 'password123');
            
            -- Кинотеатр
            INSERT INTO cinema (id, title, address) 
            VALUES ('22222222-2222-2222-2222-222222222222', 'Test Cinema', 'Test Address');
            
            -- Зал
            INSERT INTO hall (id, cinema_id, title, row_amount, row_length) 
            VALUES ('33333333-3333-3333-3333-333333333333', '22222222-2222-2222-2222-222222222222', 'Test Hall', 10, 10);
            
            -- Места
            INSERT INTO seat (id, hall_id, row_number, seat_number) 
            VALUES 
                ('44444444-4444-4444-4444-444444444444', '33333333-3333-3333-3333-333333333333', 1, 1),
                ('55555555-5555-5555-5555-555555555555', '33333333-3333-3333-3333-333333333333', 2, 2);
            
            -- Фильм
            INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration) 
            VALUES ('55555555-5555-5555-5555-555555555555', 'Test Movie', 'Test Director', 8.5, 12, 'Drama', 'Test Description', 120);
            
            -- Сеанс
            INSERT INTO session (id, movie_id, hall_id, start_time) 
            VALUES ('66666666-6666-6666-6666-666666666666', '55555555-5555-5555-5555-555555555555', '33333333-3333-3333-3333-333333333333', NOW() + INTERVAL '1 day');
            
            -- Места на сеансе
            INSERT INTO session_seat (id, session_id, seat_id, status) 
            VALUES 
                ('77777777-7777-7777-7777-777777777777', '66666666-6666-6666-6666-666666666666', '44444444-4444-4444-4444-444444444444', 0),  -- Свободно
                ('88888888-8888-8888-8888-888888888888', '66666666-6666-6666-6666-666666666666', '55555555-5555-5555-5555-555555555555', 1);  -- Занято
            
            -- Билеты
            INSERT INTO ticket (id, session_seat_id, session_id, price, status) 
            VALUES 
                ('99999999-9999-9999-9999-999999999999', '77777777-7777-7777-7777-777777777777', '66666666-6666-6666-6666-666666666666', 500.00, 0),
                ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '88888888-8888-8888-8888-888888888888', '66666666-6666-6666-6666-666666666666', 500.00, 1);
            ";
        
        await using var cmd = new NpgsqlCommand(testDataSql, connection);
        await cmd.ExecuteNonQueryAsync();
    }
}
