using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class ProcessBookingChangesTriggerTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public ProcessBookingChangesTriggerTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task InsertBooking_ShouldUpdateTicketAndSeatStatus()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var ticketId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var bookingId = Guid.NewGuid();

        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO booking (id, ticket_id, user_id, status) " +
            "VALUES (@bookingId, @ticketId, @userId, 0)", connection))
        {
            cmd.Parameters.AddWithValue("bookingId", bookingId);
            cmd.Parameters.AddWithValue("ticketId", ticketId);
            cmd.Parameters.AddWithValue("userId", Guid.Parse("11111111-1111-1111-1111-111111111111"));
            await cmd.ExecuteNonQueryAsync();
        }

        var ticketStatus = await GetTicketStatus(connection, ticketId);
        Assert.Equal(1, ticketStatus); 

        var seatId = await GetSeatIdByTicket(connection, ticketId);
        var seatStatus = await GetSeatStatus(connection, seatId);
        Assert.Equal(1, seatStatus);
    }

    [Fact]
    public async Task CancelBooking_ShouldUpdateTicketAndSeatStatus()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var bookingId = await CreateTestBooking(connection);
        var ticketId = await GetBookingTicketId(connection, bookingId);

        await using (var cmd = new NpgsqlCommand(
            "UPDATE booking SET status = 1 WHERE id = @bookingId", connection))
        {
            cmd.Parameters.AddWithValue("bookingId", bookingId);
            await cmd.ExecuteNonQueryAsync();
        }

        var ticketStatus = await GetTicketStatus(connection, ticketId);
        Assert.Equal(0, ticketStatus); 

        var seatId = await GetSeatIdByTicket(connection, ticketId);
        var seatStatus = await GetSeatStatus(connection, seatId);
        Assert.Equal(0, seatStatus);
    }

    private async Task<Guid> CreateTestBooking(NpgsqlConnection connection)
    {
        var bookingId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO booking (id, ticket_id, user_id, status) " +
            "VALUES (@bookingId, @ticketId, @userId, 0) RETURNING id", connection))
        {
            cmd.Parameters.AddWithValue("bookingId", bookingId);
            cmd.Parameters.AddWithValue("ticketId", Guid.Parse("99999999-9999-9999-9999-999999999999"));
            cmd.Parameters.AddWithValue("userId", Guid.Parse("11111111-1111-1111-1111-111111111111"));
            return (Guid)await cmd.ExecuteScalarAsync();
        }
    }

    private async Task<int> GetTicketStatus(NpgsqlConnection connection, Guid ticketId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT status FROM ticket WHERE id = @ticketId", connection);
        cmd.Parameters.AddWithValue("ticketId", ticketId);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private async Task<int> GetSeatStatus(NpgsqlConnection connection, Guid seatId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT status FROM session_seat WHERE id = @seatId", connection);
        cmd.Parameters.AddWithValue("seatId", seatId);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private async Task<Guid> GetSeatIdByTicket(NpgsqlConnection connection, Guid ticketId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT session_seat_id FROM ticket WHERE id = @ticketId", connection);
        cmd.Parameters.AddWithValue("ticketId", ticketId);
        return (Guid)await cmd.ExecuteScalarAsync();
    }

    private async Task<Guid> GetBookingTicketId(NpgsqlConnection connection, Guid bookingId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT ticket_id FROM booking WHERE id = @bookingId", connection);
        cmd.Parameters.AddWithValue("bookingId", bookingId);
        return (Guid)await cmd.ExecuteScalarAsync();
    }
}