using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace DataAccess.Models;

public class SessionSeatDb
{
    internal SessionSeatDb() { }
    
    public SessionSeatDb(Guid id, Guid sessionId, Guid seatId, SessionSeatStatusEnum status)
    {
        Id = id;
        SessionId = sessionId;
        SeatId = seatId;
        Status = status;
    }
    
    public Guid Id { get; set; }

    [Required] 
    public Guid SessionId { get; set; }
    
    [Required] 
    public Guid SeatId { get; set; }
    
    [Required]
    [EnumDataType(typeof(SessionSeatStatusEnum))]
    public SessionSeatStatusEnum Status { get; set; }
    
    public virtual TicketDb Ticket { get; set; }     
    public virtual SeatDb Seat { get; set; }         
    public virtual SessionDb Session { get; set; }  
}
