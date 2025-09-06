using Domain.Enums;
using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class MovieDtoConverter
{
    public Movie ToDomain(MovieRequestDto dto, Guid? id = null)
    {
        return new Movie(
            id ?? Guid.NewGuid(),
            dto.Title,
            dto.Director,
            dto.Rating,
            (AgeLimitEnum)dto.AgeLimit,
            dto.Genre,
            dto.Description,
            dto.Duration);
    }

    public MovieResponseDto ToResponseDto(Movie movie)
    {
        return new MovieResponseDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Director = movie.Director,
            Rating = movie.Rating,
            AgeLimit = (int)movie.AgeLimit,
            Genre = movie.Genre,
            Description = movie.Description,
            Duration = movie.Duration
        };
    }
}
