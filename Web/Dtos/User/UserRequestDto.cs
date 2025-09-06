using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class UserRequestDto
{
    [Required]
    [MaxLength(256)]
    public string Name { get; set; }
    
    [Required]
    public DateTime Birthday { get; set; }
    
    [Required]
    [MinLength(5), MaxLength(50)]
    public string Login { get; set; }
    
    [Required]
    [MinLength(8), MaxLength(256)]
    public string Password { get; set; }
}