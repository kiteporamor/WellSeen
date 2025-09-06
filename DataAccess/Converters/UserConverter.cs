using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class UserConverter
{
    public static UserDb ToDb(this User user) => new(
        user.Id,
        user.Name,
        user.Birthday,
        user.Login,
        user.Password,
        user.BonusPoints
    );

    public static User ToDomain(this UserDb userDb) => new()
    {
        Id = userDb.Id,
        Name = userDb.Name,
        Birthday = userDb.Birthday,
        Login = userDb.Login,
        Password = userDb.Password,
        BonusPoints = userDb.BonusPoints
    };
}