using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models;

public class SessionSeat
{
    public SessionSeat() { }
    
    public SessionSeat(Guid id, Guid sessionId, Guid seatId, SessionSeatStatusEnum status)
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
}