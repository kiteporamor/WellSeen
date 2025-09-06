using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class SessionFilterDtoConverter
{
    public SessionFilter ToDomain(SessionFilterDto dto)
    {
        return new SessionFilter
        {
            CinemaTitle = dto.CinemaTitle,
            MovieTitle = dto.MovieTitle,
            Date = dto.Date
        };
    }

    public SessionFilterDto ToDto(SessionFilter domain)
    {
        return new SessionFilterDto
        {
            CinemaTitle = domain.CinemaTitle,
            MovieTitle = domain.MovieTitle,
            Date = domain.Date
        };
    }
}