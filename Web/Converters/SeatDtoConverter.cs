using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class SeatDtoConverter
{
    public Seat ToDomain(SeatRequestDto dto, Guid? id = null)
    {
        return new Seat(
            id ?? Guid.NewGuid(),
            dto.HallId,
            dto.RowNumber,
            dto.SeatNumber);
    }

    public SeatResponseDto ToResponseDto(Seat seat)
    {
        return new SeatResponseDto
        {
            Id = seat.Id,
            HallId = seat.HallId,
            RowNumber = seat.RowNumber,
            SeatNumber = seat.SeatNumber
        };
    }
}
