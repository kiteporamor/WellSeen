using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class BookTicketProcedureTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public BookTicketProcedureTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task BookTicket_WithAvailableSeat_ShouldBookSuccessfully()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var sessionSeatId = Guid.Parse("77777777-7777-7777-7777-777777777777"); // Свободное место

        var result = await BookTicket(connection, userId, sessionSeatId);

        Assert.NotNull(result.bookingId);
        Assert.Equal(userId, result.userId);
        Assert.Equal(0, result.status);
    }

    [Fact]
    public async Task BookTicket_WithOccupiedSeat_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var sessionSeatId = Guid.Parse("88888888-8888-8888-8888-888888888888"); // Занятое место

        await Assert.ThrowsAsync<PostgresException>(() => BookTicket(connection, userId, sessionSeatId));
    }

    [Fact]
    public async Task BookTicket_WithNonExistentSessionSeat_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var nonExistentSessionSeatId = Guid.Parse("00000000-0000-0000-0000-000000000000");

        await Assert.ThrowsAsync<PostgresException>(() => BookTicket(connection, userId, nonExistentSessionSeatId));
    }

    [Fact]
    public async Task BookTicket_WithNonExistentUser_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var nonExistentUserId = Guid.Parse("00000000-0000-0000-0000-000000000000");
        var sessionSeatId = Guid.Parse("77777777-7777-7777-7777-777777777777"); // Свободное место

        await Assert.ThrowsAsync<PostgresException>(() => BookTicket(connection, nonExistentUserId, sessionSeatId));
    }

    [Fact]
    public async Task BookTicket_WithNoAvailableTicket_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        
        var newSeatId = Guid.NewGuid();
        var newSessionSeatId = Guid.NewGuid();
        
        await using (var cmd = new NpgsqlCommand(@"
        INSERT INTO seat (id, hall_id, row_number, seat_number) 
        VALUES (@seatId, '33333333-3333-3333-3333-333333333333', 5, 5);
        
        INSERT INTO session_seat (id, session_id, seat_id, status) 
        VALUES (@sessionSeatId, '66666666-6666-6666-6666-666666666666', @seatId, 0)", connection))
        {
            cmd.Parameters.AddWithValue("seatId", newSeatId);
            cmd.Parameters.AddWithValue("sessionSeatId", newSessionSeatId);
            await cmd.ExecuteNonQueryAsync();
        }

        await Assert.ThrowsAsync<PostgresException>(() => BookTicket(connection, userId, newSessionSeatId));
    }

    private async Task<(Guid bookingId, Guid ticketId, Guid userId, DateTime bookingTime, int status)> 
        BookTicket(NpgsqlConnection connection, Guid userId, Guid sessionSeatId)
    {
        await using var cmd = new NpgsqlCommand("CALL book_ticket_proc(@userId, @sessionSeatId, NULL, NULL, NULL, NULL, NULL)", connection);
        
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("sessionSeatId", sessionSeatId);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return (
                reader.GetGuid(0),    // booking_id
                reader.GetGuid(1),    // ticket_id
                reader.GetGuid(2),    // user_id
                reader.GetDateTime(3),// booking_time
                reader.GetInt32(4)   // status
            );
        }
        
        throw new Exception("No results returned from procedure");
    }
}