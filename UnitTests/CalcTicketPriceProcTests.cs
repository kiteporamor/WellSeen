using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;

public class CalculateTicketPriceTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public CalculateTicketPriceTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CalculatePrice_WithoutBonuses_ShouldCalculateCorrectly()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        const decimal basePrice = 1000.00m;
        const bool useBonus = false;

        var result = await CalculateTicketPrice(connection, userId, basePrice, useBonus);

        Assert.True(result.finalPrice > 0);
        Assert.True(result.discountAmount >= 0);
        Assert.Equal(0, result.bonusUsed); 
        Assert.Equal(basePrice - result.discountAmount, result.finalPrice);
    }

    [Fact]
    public async Task CalculatePrice_WithBonuses_ShouldApplyBonusDiscount()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        const decimal basePrice = 1000.00m;
        const bool useBonus = true;

        await SetUserBonusPoints(connection, userId, 500);

        var result = await CalculateTicketPrice(connection, userId, basePrice, useBonus);

        Assert.True(result.finalPrice > 0);
        Assert.True(result.discountAmount >= 0);
        Assert.True(result.bonusUsed > 0);
        Assert.Equal(basePrice - result.discountAmount - result.bonusUsed, result.finalPrice);
    }

    [Fact]
    public async Task CalculatePrice_WithLargeBonuses_ShouldCapAt30Percent()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        const decimal basePrice = 1000.00m;
        const bool useBonus = true;
        
        await SetUserBonusPoints(connection, userId, 10000);

        var result = await CalculateTicketPrice(connection, userId, basePrice, useBonus);

        Assert.True(result.bonusUsed <= basePrice * 0.3m); 
        Assert.Equal(basePrice * 0.3m, result.bonusUsed, 2);
    }

    [Fact]
    public async Task CalculatePrice_ForNonExistentUser_ShouldThrowException()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
    
        var nonExistentUserId = Guid.NewGuid();
        const decimal basePrice = 1000.00m;
        const bool useBonus = true;

        await Assert.ThrowsAsync<InvalidCastException>(() => 
            CalculateTicketPrice(connection, nonExistentUserId, basePrice, useBonus));
    }

    private async Task SetUserBonusPoints(NpgsqlConnection connection, Guid userId, decimal points)
    {
        await using var cmd = new NpgsqlCommand(
            @"UPDATE ""user"" SET bonus_points = @points WHERE id = @userId", 
            connection);
        
        cmd.Parameters.AddWithValue("points", points);
        cmd.Parameters.AddWithValue("userId", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<(decimal finalPrice, decimal discountAmount, decimal bonusUsed)> 
        CalculateTicketPrice(NpgsqlConnection connection, Guid userId, decimal basePrice, bool useBonus)
    {
        await using var cmd = new NpgsqlCommand(
            "CALL calculate_ticket_price(@userId, @basePrice, @useBonus, NULL, NULL, NULL)", 
            connection);
        
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("basePrice", basePrice);
        cmd.Parameters.AddWithValue("useBonus", useBonus);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return (
                reader.GetDecimal(0),    // final_price
                reader.GetDecimal(1),    // discount_amount
                reader.GetDecimal(2)    // bonus_used
            );
        }
        
        throw new Exception("No results returned from procedure");
    }
}