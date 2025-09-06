namespace Web.Dtos;

public class SessionResponseDto
{
    public Guid Id { get; set; }
    public Guid HallId { get; set; }
    public Guid MovieId { get; set; }
    public DateTime StartTime { get; set; }
}
