using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class HallConverter
{
    public static HallDb ToDb(this Hall hall) => new(
        hall.Id,
        hall.CinemaId,
        hall.Title,
        hall.RowAmount,
        hall.RowLength
    );

    public static Hall ToDomain(this HallDb hallDb) => new()
    {
        Id = hallDb.Id,
        CinemaId = hallDb.CinemaId,
        Title = hallDb.Title,
        RowAmount = hallDb.RowAmount,
        RowLength = hallDb.RowLength
    };
}