using Domain.Enums;

namespace Web.Dtos;

public class TicketResponseDto
{
    public Guid Id { get; set; }
    public Guid SessionSeatId { get; set; }
    public Guid SessionId { get; set; }
    public double Price { get; set; }
    public TicketStatusEnum Status { get; set; }
}