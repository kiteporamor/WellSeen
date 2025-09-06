using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class LogBookingChangesTriggerTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public LogBookingChangesTriggerTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task InsertBooking_ShouldCreateHistoryRecord()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var ticketId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var bookingId = Guid.NewGuid();

        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO booking (id, ticket_id, user_id, status) " +
            "VALUES (@bookingId, @ticketId, @userId, 0)", connection))
        {
            cmd.Parameters.AddWithValue("bookingId", bookingId);
            cmd.Parameters.AddWithValue("ticketId", ticketId);
            cmd.Parameters.AddWithValue("userId", userId);
            await cmd.ExecuteNonQueryAsync();
        }

        var historyCount = await GetHistoryRecordsCount(connection, bookingId);
        Assert.Equal(1, historyCount);
    }

    [Fact]
    public async Task UpdateBookingStatus_ShouldCreateHistoryRecord()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var bookingId = await CreateTestBooking(connection);

        await using (var cmd = new NpgsqlCommand(
            "UPDATE booking SET status = 1 WHERE id = @bookingId", connection))
        {
            cmd.Parameters.AddWithValue("bookingId", bookingId);
            await cmd.ExecuteNonQueryAsync();
        }

        var historyCount = await GetHistoryRecordsCount(connection, bookingId);
        Assert.Equal(2, historyCount);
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

            var result = await cmd.ExecuteScalarAsync();
            return result is Guid guid ? guid : Guid.Parse(result?.ToString()!);
        }
    }
    private async Task<int> GetHistoryRecordsCount(NpgsqlConnection connection, Guid bookingId)
    {
        await using var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM booking_history WHERE booking_id = @bookingId", connection);
        cmd.Parameters.AddWithValue("bookingId", bookingId);

        var result = await cmd.ExecuteScalarAsync();
        return result is int count ? count : Convert.ToInt32(result);
    }

}
