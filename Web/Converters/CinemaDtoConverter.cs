using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class CinemaDtoConverter
{
    public Cinema ToDomain(CinemaRequestDto dto, Guid? id = null)
    {
        return new Cinema(
            id ?? Guid.NewGuid(),
            dto.Title,
            dto.Address);
    }

    public CinemaResponseDto ToResponseDto(Cinema cinema)
    {
        return new CinemaResponseDto
        {
            Id = cinema.Id,
            Title = cinema.Title,
            Address = cinema.Address
        };
    }
}
