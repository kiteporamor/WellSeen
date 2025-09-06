using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class SessionSeatConverter
{
    public static SessionSeatDb ToDb(this SessionSeat sessionSeat) => new(
        sessionSeat.Id,
        sessionSeat.SessionId,
        sessionSeat.SeatId,
        sessionSeat.Status
    );

    public static SessionSeat ToDomain(this SessionSeatDb sessionSeatDb) => new()
    {
        Id = sessionSeatDb.Id,
        SessionId = sessionSeatDb.SessionId,
        SeatId = sessionSeatDb.SeatId,
        Status = sessionSeatDb.Status
    };
}