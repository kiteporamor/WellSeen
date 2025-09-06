using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class BookingConverter
{
    public static BookingDb ToDb(this Booking booking) => new(
        booking.Id,
        booking.TicketId,
        booking.UserId,
        booking.BookingTime,
        booking.Status
    );

    public static Booking ToDomain(this BookingDb bookingDb) => new()
    {
        Id = bookingDb.Id,
        TicketId = bookingDb.TicketId,
        UserId = bookingDb.UserId,
        BookingTime = bookingDb.BookingTime,
        Status = bookingDb.Status
    };
}