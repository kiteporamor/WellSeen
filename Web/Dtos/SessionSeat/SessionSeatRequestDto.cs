using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class SessionSeatRequestDto
{
    [Required]
    public Guid SessionId { get; set; }
    
    [Required]
    public Guid SeatId { get; set; }
    
    [Required]
    [EnumDataType(typeof(SessionSeatStatusEnum))]
    public SessionSeatStatusEnum Status { get; set; }
}