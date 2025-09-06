using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class SeatRequestDto
{
    [Required]
    public Guid HallId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int RowNumber { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int SeatNumber { get; set; }
}