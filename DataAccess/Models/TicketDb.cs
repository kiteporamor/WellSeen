using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace DataAccess.Models;

public class TicketDb
{
    internal TicketDb() { }
    
    public TicketDb(Guid id, Guid sessionSeatId, Guid sessionId, double price, TicketStatusEnum status)
    {
        Id = id;
        SessionSeatId = sessionSeatId;
        SessionId = sessionId;
        Price = price;
        Status = status;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    public Guid SessionSeatId { get; set; }
    
    [Required]
    public Guid SessionId { get; set; }
    
    [Required]
    [Range(0, 10)]
    public double Price { get; set; }
    
    [Required]
    [EnumDataType(typeof(TicketStatusEnum))]
    public TicketStatusEnum Status { get; set; }
    
    public virtual SessionSeatDb SessionSeat { get; set; } 
    public virtual BookingDb Booking { get; set; }         
    public virtual SessionDb Session { get; set; }         
}
