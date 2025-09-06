using Npgsql;
using Xunit;
using System;
using System.Threading.Tasks;
using Assert = Xunit.Assert;

public class CalcTicketDiscountFunctionTests : IClassFixture<TestDatabaseFixture>
{
    private readonly TestDatabaseFixture _fixture;

    public CalcTicketDiscountFunctionTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CalcTicketDiscount_ForChildUnder12_ShouldReturn15PercentDiscount()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var childUserId = Guid.NewGuid();
        var basePrice = 1000.00m;
        var expectedDiscount = basePrice * 0.15m;
        
        await using (var cmd = new NpgsqlCommand(
            @"INSERT INTO ""user"" (id, name, birthday, login, password) 
              VALUES (@id, 'Child User', CURRENT_DATE - INTERVAL '11 years', 'childuser', 'password123')", 
            connection))
        {
            cmd.Parameters.AddWithValue("id", childUserId);
            await cmd.ExecuteNonQueryAsync();
        }

        var actualDiscount = await CalculateDiscount(connection, childUserId, basePrice);
        
        Assert.Equal(expectedDiscount, actualDiscount);
    }

    [Fact]
    public async Task CalcTicketDiscount_ForAdult_ShouldReturnNoDiscount()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var adultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111"); 
        var basePrice = 1000.00m;
        var expectedDiscount = 0.00m;

        var actualDiscount = await CalculateDiscount(connection, adultUserId, basePrice);
        
        Assert.Equal(expectedDiscount, actualDiscount);
    }

    [Fact]
    public async Task CalcTicketDiscount_ForSeniorOver60_ShouldReturn15PercentDiscount()
    {
        await using var connection = new NpgsqlConnection(_fixture.TestConnectionString);
        await connection.OpenAsync();
        
        var seniorUserId = Guid.NewGuid();
        var basePrice = 1000.00m;
        var expectedDiscount = basePrice * 0.15m;
        
        await using (var cmd = new NpgsqlCommand(
            @"INSERT INTO ""user"" (id, name, birthday, login, password) 
              VALUES (@id, 'Senior User', CURRENT_DATE - INTERVAL '65 years', 'senioruser', 'password123')", 
            connection))
        {
            cmd.Parameters.AddWithValue("id", seniorUserId);
            await cmd.ExecuteNonQueryAsync();
        }

        var actualDiscount = await CalculateDiscount(connection, seniorUserId, basePrice);
        
        Assert.Equal(expectedDiscount, actualDiscount);
    }
    
    private async Task<decimal> CalculateDiscount(NpgsqlConnection connection, Guid userId, decimal basePrice)
    {
        await using var cmd = new NpgsqlCommand("SELECT calc_ticket_discount(@userId, @basePrice)", connection);
        
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("basePrice", basePrice);
        
        var result = await cmd.ExecuteScalarAsync();
        return (decimal)result;
    }
}