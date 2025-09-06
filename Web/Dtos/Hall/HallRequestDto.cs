using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class HallRequestDto
{
    [Required]
    public Guid CinemaId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Title { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int RowAmount { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int RowLength { get; set; }
}