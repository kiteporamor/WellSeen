using Domain.Enums;

namespace Web.Dtos;

public class BookingViewResponseDto
{
    public Guid Id { get; set; }
    public DateTime SessionStart { get; set; }
    public string MovieTitle { get; set; }
    public string HallTitle { get; set; }
    public int SeatRow { get; set; }
    public int SeatNumber { get; set; }
    public double BasePrice { get; set; }
    public double CalculatedDiscount { get; set; }
    public double BonusDiscount { get; set; }
    public double FinalPrice { get; set; }
    public BookingStatusEnum Status { get; set; }
    public bool IsActive { get; set; }
}