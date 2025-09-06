using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Admin
{
    public Admin() { }
    
    public Admin(Guid id, Guid cinemaId, string name, string login, string password)
    {
        Id = id;
        CinemaId = cinemaId;
        Name = name;
        Login = login;
        Password = password;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    public Guid CinemaId { get; set; }
    
    [Required] 
    [MaxLength(256)]
    public string Name { get; set; }
    
    [Required] 
    [MinLength(5), MaxLength(50)]
    public string Login { get; set; }
    
    [Required] 
    [MinLength(8), MaxLength(256)]
    public string Password { get; set; }
}