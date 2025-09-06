using Domain.Enums;

namespace Web.Dtos;

public class SessionDetailedResponseDto
{
    public Guid Id { get; set; }
    public string CinemaTitle { get; set; }
    public string MovieTitle { get; set; }
    public string MovieGenre { get; set; }
    public int Duration { get; set; }
    public int AgeLimit { get; set; }
    public DateTime StartTime { get; set; }
}
