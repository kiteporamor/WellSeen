using Domain.Enums;
using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class BookingDtoConverter
{
    public BookingResponseDto ToResponseDto(Booking? booking)
    {
        if (booking == null)
            return null;
        return new BookingResponseDto
        {
            Id = booking.Id,
            TicketId = booking.TicketId,
            UserId = booking.UserId,
            BookingTime = booking.BookingTime,
            Status = booking.Status,
            IsActive = booking.Status == BookingStatusEnum.Active
        };
    }
}

public class BookParamsDtoConverter
{
    public BookTicketParams ToDomain(BookingRequestDto dto)
    {
        return new BookTicketParams
        {
            UserId = dto.UserId,
            SessionSeatId = dto.SessionSeatId,
        };
    }
}