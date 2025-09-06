using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Web.Dtos;

public class BookingRequestDto
{
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    public Guid SessionSeatId { get; set; }
}
