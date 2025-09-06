using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;
public class AdminRequestDto
{
    [Required]
    public Guid CinemaId { get; set; }
    
    [Required]
    [MaxLength(256)]
    public string Name { get; set; }
    
    [Required]
    [MinLength(5)]
    [MaxLength(50)]
    public string Login { get; set; }
    
    [Required]
    [MinLength(8)]
    [MaxLength(256)]
    public string Password { get; set; }
}