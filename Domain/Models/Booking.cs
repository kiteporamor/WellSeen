using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using Domain.Enums;

namespace Domain.Models;

public class Booking
{
    public Booking() { }
    
    public Booking(Guid id, Guid ticketId, Guid userId, DateTime bookingTime, BookingStatusEnum status)
    {
        Id = id;
        TicketId = ticketId;
        UserId = userId;
        BookingTime = bookingTime;
        Status = status;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    public Guid TicketId { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    [PreviousDate]
    public DateTime BookingTime { get; set; }
    
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum Status { get; set; }
}

public class BookTicketParams
{
    public BookTicketParams() { }
    public BookTicketParams(Guid userId, Guid sessionSeatId)
    {
        UserId = userId;
        SessionSeatId = sessionSeatId;
    }
    
    public Guid UserId { get; set; }
    public Guid SessionSeatId { get; set; }
}
