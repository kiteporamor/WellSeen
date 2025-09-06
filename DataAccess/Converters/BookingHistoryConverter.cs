using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class BookingHistoryConverter
{
    public static BookingHistoryDb ToDb(this BookingHistory history) => new(
        history.Id,
        history.BookingId,
        history.UserId,
        history.SessionId,
        history.OldStatus,
        history.NewStatus,
        history.ChangeTime
    );

    public static BookingHistory ToDomain(this BookingHistoryDb historyDb) => new()
    {
        Id = historyDb.Id,
        BookingId = historyDb.BookingId,
        UserId = historyDb.UserId,
        SessionId = historyDb.SessionId,
        OldStatus = historyDb.OldStatus,
        NewStatus = historyDb.NewStatus,
        ChangeTime = historyDb.ChangeTime
    };
}