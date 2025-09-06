using Domain.Enums;

namespace Web.Dtos;

public class BookingResponseDto
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid UserId { get; set; }
    public DateTime BookingTime { get; set; }
    public BookingStatusEnum Status { get; set; }
    public bool IsActive { get; set; }
}