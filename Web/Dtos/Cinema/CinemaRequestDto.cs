using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class CinemaRequestDto
{
    [Required]
    [MaxLength(256)]
    public string Title { get; set; }
    
    [Required]
    [MaxLength(512)]
    public string Address { get; set; }
}