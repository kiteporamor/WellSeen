using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class SessionSeatDtoConverter
{
    public SessionSeat ToDomain(SessionSeatRequestDto dto, Guid? id = null)
    {
        return new SessionSeat(
            id ?? Guid.NewGuid(),
            dto.SessionId,
            dto.SeatId,
            dto.Status);
    }

    public SessionSeatResponseDto ToResponseDto(SessionSeat sessionSeat)
    {
        return new SessionSeatResponseDto
        {
            Id = sessionSeat.Id,
            SessionId = sessionSeat.SessionId,
            SeatId = sessionSeat.SeatId,
            Status = sessionSeat.Status
        };
    }
}
