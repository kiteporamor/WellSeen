using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class SessionDetailedDtoConverter
{
    public SessionDetailedResponseDto ToResponseDto(SessionDetailed sessionDetailed)
    {
        return new SessionDetailedResponseDto
        {
            Id = sessionDetailed.Session.Id,
            CinemaTitle = sessionDetailed.Cinema.Title,
            MovieTitle = sessionDetailed.Movie.Title,
            MovieGenre = sessionDetailed.Movie.Genre,
            Duration = sessionDetailed.Movie.Duration,
            AgeLimit = (int)sessionDetailed.Movie.AgeLimit,
            StartTime = sessionDetailed.Session.StartTime
        };
    }
}