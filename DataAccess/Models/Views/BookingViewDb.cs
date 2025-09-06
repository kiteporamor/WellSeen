using Domain.Enums;

namespace DataAccess.Models;

public class BookingViewDb
{
    public BookingViewDb() { }
    
    public BookingViewDb(Guid id, DateTime sessionStart, string movieTitle, string hallTitle, int seatRow, 
        int seatNumber, double basePrice, double calculatedDiscount, double bonusDiscount, double finalPrice,
        BookingStatusEnum status, bool isActive)
    {
        Id = id;
        SessionStart = sessionStart;
        MovieTitle = movieTitle;
        HallTitle = hallTitle;
        SeatRow = seatRow;
        SeatNumber = seatNumber;
        BasePrice = basePrice;
        CalculatedDiscount = calculatedDiscount;
        BonusDiscount = bonusDiscount;
        FinalPrice = finalPrice;
        Status = status;
        IsActive = isActive;
    }
    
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