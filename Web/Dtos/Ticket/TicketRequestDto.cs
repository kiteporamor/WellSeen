using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class TicketRequestDto
{
    [Required]
    public Guid SessionSeatId { get; set; }
    
    [Required]
    public Guid SessionId { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public double Price { get; set; }
    
    [Required]
    [EnumDataType(typeof(TicketStatusEnum))]
    public TicketStatusEnum Status { get; set; }
}