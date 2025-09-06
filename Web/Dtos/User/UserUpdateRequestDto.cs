using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class UserUpdateRequestDto
{
    [MaxLength(256)]
    public string? Name { get; set; }
    
    public DateTime? Birthday { get; set; }
    
    [MinLength(5), MaxLength(50)]
    public string? Login { get; set; }
    
    [MinLength(8), MaxLength(256)]
    public string? Password { get; set; }
}