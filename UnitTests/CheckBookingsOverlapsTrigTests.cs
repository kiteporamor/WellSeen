using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class BookingOverlapTriggerTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public BookingOverlapTriggerTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Trigger_ShouldCancelOverlappingBookings()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    
        var session1Id = await CreateTestSession(connection, "14:00", 120);
        var booking1Id = await CreateTestBooking(connection, userId, session1Id);

        await Task.Delay(100);
    
        var session2Id = await CreateTestSession(connection, "15:00", 120);
        var booking2Id = await CreateTestBooking(connection, userId, session2Id);

        await Task.Delay(100);

        await using var cmdCheckBooking1 = new NpgsqlCommand(
            "SELECT status FROM booking WHERE id = @bookingId", connection);
        cmdCheckBooking1.Parameters.AddWithValue("bookingId", booking1Id);
        var booking1Status = (int)await cmdCheckBooking1.ExecuteScalarAsync();
        Assert.Equal(2, booking1Status); 

        await using var cmdCheckHistory = new NpgsqlCommand(
            "SELECT COUNT(*) FROM booking_history " +
            "WHERE booking_id = @bookingId AND old_status = 0 AND new_status = 1", connection);
        cmdCheckHistory.Parameters.AddWithValue("bookingId", booking1Id);
        var historyCount = (long)await cmdCheckHistory.ExecuteScalarAsync();
        Assert.Equal(0, historyCount);
    }

    [Fact]
    public async Task Trigger_ShouldNotCancelNonOverlappingBookings()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        
        var session1Id = await CreateTestSession(connection, "10:00", 120);
        var booking1Id = await CreateTestBooking(connection, userId, session1Id);

        var session2Id = await CreateTestSession(connection, "14:00", 120);
        
        var booking2Id = await CreateTestBooking(connection, userId, session2Id);

        await using var cmdCheckBooking1 = new NpgsqlCommand(
            "SELECT status FROM booking WHERE id = @bookingId", connection);
        cmdCheckBooking1.Parameters.AddWithValue("bookingId", booking1Id);
        var booking1Status = (int)await cmdCheckBooking1.ExecuteScalarAsync();
        Assert.Equal(2, booking1Status); // 0 = Active

        await using var cmdCheckHistory = new NpgsqlCommand(
            "SELECT COUNT(*) FROM booking_history " +
            "WHERE booking_id = @bookingId AND new_status = 1", connection);
        cmdCheckHistory.Parameters.AddWithValue("bookingId", booking1Id);
        var historyCount = (long)await cmdCheckHistory.ExecuteScalarAsync();
        Assert.Equal(0, historyCount);
    }
    
    [Fact]
    public async Task Trigger_ShouldNotCancelCompletedBookings()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        
        var session1Id = await CreateTestSession(connection, "14:00", 120);
        var booking1Id = await CreateTestBooking(connection, userId, session1Id, 1); 

        var session2Id = await CreateTestSession(connection, "15:00", 120);
        
        var booking2Id = await CreateTestBooking(connection, userId, session2Id);

        await using var cmdCheckBooking1 = new NpgsqlCommand(
            "SELECT status FROM booking WHERE id = @bookingId", connection);
        cmdCheckBooking1.Parameters.AddWithValue("bookingId", booking1Id);
        var booking1Status = (int)await cmdCheckBooking1.ExecuteScalarAsync();
        Assert.Equal(1, booking1Status); 
    }

    private async Task<Guid> CreateTestSession(NpgsqlConnection connection, string startTime, int durationMinutes)
    {
        var movieId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration) " +
            "VALUES (@id, 'Test Movie', 'Director', 8.5, 12, 'Drama', 'Test Description', @duration)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", movieId);
            cmd.Parameters.AddWithValue("duration", durationMinutes);
            await cmd.ExecuteNonQueryAsync();
        }
        
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO session (id, movie_id, hall_id, start_time) " +
            "VALUES (@id, @movieId, '33333333-3333-3333-3333-333333333333', @startTime)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", sessionId);
            cmd.Parameters.AddWithValue("movieId", movieId);
            cmd.Parameters.AddWithValue("startTime", DateTime.Today.Add(TimeSpan.Parse(startTime)));
            await cmd.ExecuteNonQueryAsync();
        }
        
        var random = new Random();
        var rowNumber = random.Next(1, 10);
        var seatNumber = random.Next(1, 10); 
        
        var seatId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO seat (id, hall_id, row_number, seat_number) " +
            "VALUES (@id, '33333333-3333-3333-3333-333333333333', @rowNumber, @seatNumber)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", seatId);
            cmd.Parameters.AddWithValue("rowNumber", rowNumber);
            cmd.Parameters.AddWithValue("seatNumber", seatNumber);
            await cmd.ExecuteNonQueryAsync();
        }
        
        var sessionSeatId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO session_seat (id, session_id, seat_id, status) " +
            "VALUES (@id, @sessionId, @seatId, 0)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", sessionSeatId);
            cmd.Parameters.AddWithValue("sessionId", sessionId);
            cmd.Parameters.AddWithValue("seatId", seatId);
            await cmd.ExecuteNonQueryAsync();
        }
        
        var ticketId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO ticket (id, session_seat_id, session_id, price, status) " +
            "VALUES (@id, @sessionSeatId, @sessionId, 500.00, 0)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", ticketId);
            cmd.Parameters.AddWithValue("sessionSeatId", sessionSeatId);
            cmd.Parameters.AddWithValue("sessionId", sessionId);
            await cmd.ExecuteNonQueryAsync();
        }

        return sessionId;
    }

    private async Task<Guid> CreateTestBooking(NpgsqlConnection connection, Guid userId, Guid sessionId, int status = 0)
    {
        var bookingId = Guid.NewGuid();
        
        var ticketId = Guid.Empty;
        await using (var cmd = new NpgsqlCommand(
            "SELECT id FROM ticket WHERE session_id = @sessionId LIMIT 1",
            connection))
        {
            cmd.Parameters.AddWithValue("sessionId", sessionId);
            ticketId = (Guid)await cmd.ExecuteScalarAsync();
        }
        
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO booking (id, ticket_id, user_id, booking_time, status) " +
            "VALUES (@id, @ticketId, @userId, CURRENT_TIMESTAMP, @status)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", bookingId);
            cmd.Parameters.AddWithValue("ticketId", ticketId);
            cmd.Parameters.AddWithValue("userId", userId);
            cmd.Parameters.AddWithValue("status", status);
            await cmd.ExecuteNonQueryAsync();
        }

        return bookingId;
    }

    private async Task CreateTestUser(NpgsqlConnection connection, Guid userId, string uniqueLogin)
    {
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO \"user\" (id, name, birthday, login, password) " +
            "VALUES (@id, 'Test User', '2000-01-01', @login, 'password123')",
            connection))
        {
            cmd.Parameters.AddWithValue("id", userId);
            cmd.Parameters.AddWithValue("login", uniqueLogin);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}