using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class SeatConverter
{
    public static SeatDb ToDb(this Seat seat) => new(
        seat.Id,
        seat.HallId,
        seat.RowNumber,
        seat.SeatNumber
    );

    public static Seat ToDomain(this SeatDb seatDb) => new()
    {
        Id = seatDb.Id,
        HallId = seatDb.HallId,
        RowNumber = seatDb.RowNumber,
        SeatNumber = seatDb.SeatNumber
    };
}