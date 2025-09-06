using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class SessionUpdateTriggerTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;
    private static readonly object _lock = new object();
    private static int _seatCounter = 0;

    public SessionUpdateTriggerTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Trigger_ShouldNotExpireBookings_WhenSessionTimeNotChanged()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var testId = Guid.NewGuid().ToString("N").Substring(0, 8);
        
        var sessionId = await CreateTestSession(connection, "14:00", 120, testId);
        var bookingId = await CreateTestBooking(connection, userId, sessionId);

        await UpdateSessionWithoutTimeChange(connection, sessionId);

        var status = await GetBookingStatus(connection, bookingId);
        Assert.Equal(2, status); 
        
        var historyCount = await GetBookingHistoryCount(connection, bookingId);
        Assert.Equal(2, historyCount);
    }

    [Fact]
    public async Task Trigger_ShouldNotExpireBookings_WhenSessionTimeChangedToFuture()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var testId = Guid.NewGuid().ToString("N").Substring(0, 8);
        
        var sessionId = await CreateTestSession(connection, "14:00", 120, testId);
        var bookingId = await CreateTestBooking(connection, userId, sessionId);

        await UpdateSessionTime(connection, sessionId, DateTime.Now.AddHours(3));

        var status = await GetBookingStatus(connection, bookingId);
        Assert.Equal(2, status); // 0 = Active
    }

    private async Task<Guid> CreateTestSession(NpgsqlConnection connection, string startTime, int durationMinutes, string testId)
    {
        var movieId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO movie (id, title, director, rating, age_limit, genre, description, duration) " +
            "VALUES (@id, @title, 'Director', 8.5, 12, 'Drama', 'Test Description', @duration)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", movieId);
            cmd.Parameters.AddWithValue("title", $"Movie {testId}");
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
        
        int rowNumber, seatNumber;
        lock (_lock)
        {
            _seatCounter++;
            rowNumber = _seatCounter;
            seatNumber = _seatCounter + 100; 
        }
        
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
            "VALUES (@id, @sessionId, @seatId, 1)", 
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
            "VALUES (@id, @sessionSeatId, @sessionId, 500.00, 1)", 
            connection))
        {
            cmd.Parameters.AddWithValue("id", ticketId);
            cmd.Parameters.AddWithValue("sessionSeatId", sessionSeatId);
            cmd.Parameters.AddWithValue("sessionId", sessionId);
            await cmd.ExecuteNonQueryAsync();
        }

        return sessionId;
    }

    private async Task<Guid> CreateTestBooking(NpgsqlConnection connection, Guid userId, Guid sessionId)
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
            "VALUES (@id, @ticketId, @userId, CURRENT_TIMESTAMP, 0)",
            connection))
        {
            cmd.Parameters.AddWithValue("id", bookingId);
            cmd.Parameters.AddWithValue("ticketId", ticketId);
            cmd.Parameters.AddWithValue("userId", userId);
            await cmd.ExecuteNonQueryAsync();
        }

        return bookingId;
    }

    private async Task UpdateSessionTime(NpgsqlConnection connection, Guid sessionId, DateTime newTime)
    {
        await using var cmd = new NpgsqlCommand(
            "UPDATE session SET start_time = @newTime WHERE id = @sessionId",
            connection);
        cmd.Parameters.AddWithValue("newTime", newTime);
        cmd.Parameters.AddWithValue("sessionId", sessionId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task UpdateSessionWithoutTimeChange(NpgsqlConnection connection, Guid sessionId)
    {
        await using var cmd = new NpgsqlCommand(
            "UPDATE session SET movie_id = movie_id WHERE id = @sessionId",
            connection);
        cmd.Parameters.AddWithValue("sessionId", sessionId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<int> GetBookingStatus(NpgsqlConnection connection, Guid bookingId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT status FROM booking WHERE id = @bookingId",
            connection);
        cmd.Parameters.AddWithValue("bookingId", bookingId);
        return (int)await cmd.ExecuteScalarAsync();
    }

    private async Task<long> GetBookingHistoryCount(NpgsqlConnection connection, Guid bookingId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM booking_history WHERE booking_id = @bookingId",
            connection);
        cmd.Parameters.AddWithValue("bookingId", bookingId);
        return (long)await cmd.ExecuteScalarAsync();
    }

    private async Task<int> GetSessionSeatStatus(NpgsqlConnection connection, Guid sessionId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT ss.status FROM session_seat ss " +
            "JOIN ticket t ON ss.id = t.session_seat_id " +
            "WHERE t.session_id = @sessionId",
            connection);
        cmd.Parameters.AddWithValue("sessionId", sessionId);
        return (int)await cmd.ExecuteScalarAsync();
    }

    private async Task<int> GetTicketStatus(NpgsqlConnection connection, Guid bookingId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT t.status FROM ticket t " +
            "JOIN booking b ON t.id = b.ticket_id " +
            "WHERE b.id = @bookingId",
            connection);
        cmd.Parameters.AddWithValue("bookingId", bookingId);
        return (int)await cmd.ExecuteScalarAsync();
    }
}
