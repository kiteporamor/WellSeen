using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class AdminConverter
{
    public static AdminDb ToDb(this Admin admin) => new(
        admin.Id,
        admin.CinemaId,
        admin.Name,
        admin.Login,
        admin.Password
    );

    public static Admin ToDomain(this AdminDb adminDb) => new()
    {
        Id = adminDb.Id,
        CinemaId = adminDb.CinemaId,
        Name = adminDb.Name,
        Login = adminDb.Login,
        Password = adminDb.Password
    };
}