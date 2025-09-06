using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class BookingViewDtoConverter
{
    public BookingViewResponseDto ToResponseDto(BookingView? booking)
    {
        if (booking == null)
            return null;
        return new BookingViewResponseDto
        {
            Id = booking.Id,
            SessionStart = booking.SessionStart,
            MovieTitle = booking.MovieTitle,
            HallTitle = booking.HallTitle,
            SeatRow = booking.SeatRow,
            SeatNumber = booking.SeatNumber,
            BasePrice = booking.BasePrice,
            CalculatedDiscount = booking.CalculatedDiscount,
            BonusDiscount = booking.BonusDiscount,
            FinalPrice = booking.FinalPrice,
            Status = booking.Status,
            IsActive = booking.IsActive
        };
    }
}