using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using Domain.Enums;

namespace DataAccess.Models;

public class BookingDb
{
    internal BookingDb() { }
    
    public BookingDb(Guid id, Guid ticketId, Guid userId, DateTime bookingTime, BookingStatusEnum status)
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
    
    public virtual TicketDb Ticket { get; set; }           
    public virtual BookingHistoryDb BookingHistory { get; set; }
    public virtual UserDb User { get; set; }              
}