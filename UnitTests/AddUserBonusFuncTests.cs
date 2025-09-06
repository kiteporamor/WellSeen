using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class AddUserBonusFunctionTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public AddUserBonusFunctionTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task AddUserBonus_ShouldAdd5PercentOfTicketPrice()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var ticketId = Guid.Parse("99999999-9999-9999-9999-999999999999"); // Цена 500.00
        var expectedBonus = 500.00m * 0.05m;

        var initialBonus = await GetUserBonus(connection, userId);

        await AddUserBonus(connection, userId, ticketId);

        var newBonus = await GetUserBonus(connection, userId);
        Assert.Equal(initialBonus + expectedBonus, newBonus);
    }

    [Fact]
    public async Task AddUserBonus_WithNonExistentTicket_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var nonExistentTicketId = Guid.NewGuid();

        await Assert.ThrowsAsync<PostgresException>(() => AddUserBonus(connection, userId, nonExistentTicketId));
    }

    private async Task AddUserBonus(NpgsqlConnection connection, Guid userId, Guid ticketId)
    {
        await using var cmd = new NpgsqlCommand("SELECT add_user_bonus(@userId, @ticketId)", connection);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("ticketId", ticketId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<decimal> GetUserBonus(NpgsqlConnection connection, Guid userId)
    {
        await using var cmd = new NpgsqlCommand("SELECT bonus_points FROM \"user\" WHERE id = @userId", connection);
        cmd.Parameters.AddWithValue("userId", userId);
        return (decimal)(await cmd.ExecuteScalarAsync());
    }
}