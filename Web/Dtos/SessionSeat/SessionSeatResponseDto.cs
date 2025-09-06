using Domain.Enums;

namespace Web.Dtos;

public class SessionSeatResponseDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid SeatId { get; set; }
    public SessionSeatStatusEnum Status { get; set; }
}