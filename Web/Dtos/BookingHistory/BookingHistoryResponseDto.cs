using Domain.Enums;

namespace Web.Dtos;

public class BookingHistoryResponseDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public Guid SessionId { get; set; }
    public BookingStatusEnum? OldStatus { get; set; }
    public BookingStatusEnum NewStatus { get; set; }
    public DateTime ChangeTime { get; set; }
}