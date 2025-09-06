using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class HallDtoConverter
{
    public Hall ToDomain(HallRequestDto dto, Guid? id = null)
    {
        return new Hall(
            id ?? Guid.NewGuid(),
            dto.CinemaId,
            dto.Title,
            dto.RowAmount,
            dto.RowLength);
    }

    public HallResponseDto ToResponseDto(Hall hall)
    {
        return new HallResponseDto
        {
            Id = hall.Id,
            CinemaId = hall.CinemaId,
            Title = hall.Title,
            RowAmount = hall.RowAmount,
            RowLength = hall.RowLength
        };
    }
}
