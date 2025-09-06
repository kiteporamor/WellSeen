using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class BookingHistoryDtoConverter
{
    public BookingHistory ToDomain(BookingHistoryRequestDto dto, Guid? id = null)
    {
        return new BookingHistory
        {
            Id = id ?? Guid.NewGuid(),
            BookingId = dto.BookingId,
            UserId = dto.UserId,
            SessionId = dto.SessionId,
            OldStatus = dto.OldStatus,
            NewStatus = dto.NewStatus,
            ChangeTime = DateTime.UtcNow
        };
    }

    public BookingHistoryResponseDto ToResponseDto(BookingHistory history)
    {
        return new BookingHistoryResponseDto
        {
            Id = history.Id,
            BookingId = history.BookingId,
            UserId = history.UserId,
            SessionId = history.SessionId,
            OldStatus = history.OldStatus,
            NewStatus = history.NewStatus,
            ChangeTime = history.ChangeTime
        };
    }
}