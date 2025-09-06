using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class CinemaConverter
{
    public static CinemaDb ToDb(this Cinema cinema) => new(
        cinema.Id,
        cinema.Title,
        cinema.Address
    );

    public static Cinema ToDomain(this CinemaDb cinemaDb) => new()
    {
        Id = cinemaDb.Id,
        Title = cinemaDb.Title,
        Address = cinemaDb.Address
    };
}