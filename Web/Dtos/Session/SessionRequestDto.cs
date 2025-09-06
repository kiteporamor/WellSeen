using System;
using System.ComponentModel.DataAnnotations;
using Domain.Attributes;

namespace Web.Dtos;

public class SessionRequestDto
{
    [Required]
    public Guid HallId { get; set; }
    
    [Required]
    public Guid MovieId { get; set; }
    
    [Required]
    [FutureDate]
    public DateTime StartTime { get; set; }
}
