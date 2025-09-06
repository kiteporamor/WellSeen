using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using Domain.Enums;

namespace DataAccess.Models;

public class BookingHistoryDb
{
    internal BookingHistoryDb() { }
    
    public BookingHistoryDb(Guid id, Guid bookingId, Guid userId, Guid sessionId,
        BookingStatusEnum? oldStatus, BookingStatusEnum newStatus, DateTime changeTime)
    {
        Id = id;
        BookingId = bookingId;
        UserId = userId;
        SessionId = sessionId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangeTime = changeTime;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    public Guid BookingId { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    public Guid SessionId { get; set; }
    
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum? OldStatus { get; set; }
    
    [Required]
    [EnumDataType(typeof(BookingStatusEnum))]
    public BookingStatusEnum NewStatus { get; set; }
    
    [Required]
    [NowDate]
    public DateTime ChangeTime { get; set; }
    
    public virtual BookingDb Booking { get; set; }  
    public virtual UserDb User { get; set; }      
    public virtual SessionDb Session { get; set; }  
}
