using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class RemoveUserBonusFunctionTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public RemoveUserBonusFunctionTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task RemoveUserBonus_ShouldRemove5PercentOfTicketPrice()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var ticketId = Guid.Parse("99999999-9999-9999-9999-999999999999"); 
        var bonusToRemove = 500.00m * 0.05m;

        await SetUserBonus(connection, userId, 100.00m);

        await RemoveUserBonus(connection, userId, ticketId);

        var newBonus = await GetUserBonus(connection, userId);
        Assert.Equal(100.00m - bonusToRemove, newBonus);
    }

    [Fact]
    public async Task RemoveUserBonus_ShouldNotGoBelowZero()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var ticketId = Guid.Parse("99999999-9999-9999-9999-999999999999");

        await SetUserBonus(connection, userId, 10.00m);

        await RemoveUserBonus(connection, userId, ticketId);

        var newBonus = await GetUserBonus(connection, userId);
        Assert.Equal(0.00m, newBonus);
    }

    private async Task RemoveUserBonus(NpgsqlConnection connection, Guid userId, Guid ticketId)
    {
        await using var cmd = new NpgsqlCommand("SELECT remove_user_bonus(@userId, @ticketId)", connection);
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

    private async Task SetUserBonus(NpgsqlConnection connection, Guid userId, decimal bonus)
    {
        await using var cmd = new NpgsqlCommand("UPDATE \"user\" SET bonus_points = @bonus WHERE id = @userId", connection);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("bonus", bonus);
        await cmd.ExecuteNonQueryAsync();
    }
}