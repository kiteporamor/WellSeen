using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class CheckSeatAvailabilityFunctionTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public CheckSeatAvailabilityFunctionTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CheckSeatAvailability_WithAvailableSeat_ReturnsTrue()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var sessionSeatId = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var seatId = Guid.Parse("44444444-4444-4444-4444-444444444444");

        var isAvailable = await CheckSeatAvailability(connection, sessionSeatId, seatId);

        Assert.True(isAvailable);
    }

    [Fact]
    public async Task CheckSeatAvailability_WithOccupiedSeat_ReturnsFalse()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
    
        var newSeatId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(@"
        INSERT INTO seat (id, hall_id, row_number, seat_number) 
        VALUES (@seatId, 
                '33333333-3333-3333-3333-333333333333', 
                4, 4)", connection))
        {
            cmd.Parameters.AddWithValue("seatId", newSeatId);
            await cmd.ExecuteNonQueryAsync();
        }
    
        var newSessionSeatId = Guid.NewGuid();
        await using (var cmd = new NpgsqlCommand(@"
        INSERT INTO session_seat (id, session_id, seat_id, status) 
        VALUES (@sessionSeatId, 
                '66666666-6666-6666-6666-666666666666', 
                @seatId, 
                1)", connection))
        {
            cmd.Parameters.AddWithValue("sessionSeatId", newSessionSeatId);
            cmd.Parameters.AddWithValue("seatId", newSeatId);
            await cmd.ExecuteNonQueryAsync();
        }
    
        var sessionSeatId = newSessionSeatId;
        var seatId = newSeatId;

        var isAvailable = await CheckSeatAvailability(connection, sessionSeatId, seatId);

        Assert.False(isAvailable);
    }
    
    [Fact]
    public async Task CheckSeatAvailability_WithNonExistentSeat_ReturnsFalse()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var sessionSeatId = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var nonExistentSeatId = Guid.Parse("00000000-0000-0000-0000-000000000000");

        var isAvailable = await CheckSeatAvailability(connection, sessionSeatId, nonExistentSeatId);

        Assert.False(isAvailable);
    }

    [Fact]
    public async Task CheckSeatAvailability_WithNonExistentSessionSeat_ReturnsFalse()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var nonExistentSessionSeatId = Guid.Parse("00000000-0000-0000-0000-000000000000");
        var seatId = Guid.Parse("44444444-4444-4444-4444-444444444444");

        var isAvailable = await CheckSeatAvailability(connection, nonExistentSessionSeatId, seatId);

        Assert.False(isAvailable);
    }

    [Fact]
    public async Task CheckSeatAvailability_WithMismatchedSeatAndSessionSeat_ReturnsFalse()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
    
        var newSeatId = Guid.NewGuid();
        var newSessionSeatId = Guid.NewGuid();
    
        await using (var cmd = new NpgsqlCommand(@"
        INSERT INTO seat (id, hall_id, row_number, seat_number) 
        VALUES (@seatId, 
                '33333333-3333-3333-3333-333333333333', 
                3, 3); 
                
        INSERT INTO session_seat (id, session_id, seat_id, status) 
        VALUES (@sessionSeatId, 
                '66666666-6666-6666-6666-666666666666', 
                @seatId, 
                0)", connection))
        {
            cmd.Parameters.AddWithValue("seatId", newSeatId);
            cmd.Parameters.AddWithValue("sessionSeatId", newSessionSeatId);
            await cmd.ExecuteNonQueryAsync();
        }
    
        var existingSessionSeatId = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var seatId = newSeatId; 

        var isAvailable = await CheckSeatAvailability(connection, existingSessionSeatId, seatId);

        Assert.False(isAvailable);
    }

    private async Task<bool> CheckSeatAvailability(NpgsqlConnection connection, Guid sessionSeatId, Guid seatId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT check_seat_availability(@sessionSeatId, @seatId)", 
            connection);
        
        cmd.Parameters.AddWithValue("sessionSeatId", sessionSeatId);
        cmd.Parameters.AddWithValue("seatId", seatId);
        
        var result = await cmd.ExecuteScalarAsync();
        return (bool)result;
    }
}