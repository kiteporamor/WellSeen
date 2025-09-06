using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class BookingViewConverter
{
    public static BookingViewDb ToDb(this BookingView booking) => new(
        booking.Id,
        booking.SessionStart,
        booking.MovieTitle,
        booking.HallTitle,
        booking.SeatRow,
        booking.SeatNumber,
        booking.BasePrice,
        booking.CalculatedDiscount,
        booking.BonusDiscount,
        booking.FinalPrice,
        booking.Status,
        booking.IsActive
    );

    public static BookingView ToDomain(this BookingViewDb bookingDb) => new()
    {
        Id = bookingDb.Id,
        SessionStart = bookingDb.SessionStart,
        MovieTitle = bookingDb.MovieTitle,
        HallTitle = bookingDb.HallTitle,
        SeatRow = bookingDb.SeatRow,
        SeatNumber = bookingDb.SeatNumber,
        BasePrice = bookingDb.BasePrice,
        CalculatedDiscount = bookingDb.CalculatedDiscount,
        BonusDiscount = bookingDb.BonusDiscount,
        FinalPrice = bookingDb.FinalPrice,
        Status = bookingDb.Status,
        IsActive = bookingDb.IsActive
    };
}