using Domain.Enums;
using Domain.Models;
using Web.Dtos;

namespace Web.Converters;

public class SessionDtoConverter
{
    public Session ToDomain(SessionRequestDto dto, Guid? id = null)
    {
        return new Session(
            id ?? Guid.NewGuid(),
            dto.HallId,
            dto.MovieId,
            dto.StartTime);
    }

    public SessionResponseDto ToResponseDto(Session session)
    {
        return new SessionResponseDto
        {
            Id = session.Id,
            HallId = session.HallId,
            MovieId = session.MovieId,
            StartTime = session.StartTime
        };
    }
}