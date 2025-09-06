using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using System.Collections.Generic;

namespace DataAccess.Models;

public class UserDb
{
    internal UserDb() { }
    
    public UserDb(Guid id, string name, DateTime birthday, string login, string password, double? bonusPoints = 0)
    {
        Id = id;
        Name = name;
        Birthday = birthday;
        Login = login;
        Password = password;
        BonusPoints = bonusPoints;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(256)]
    public string Name { get; set; }
    
    [Required]
    [PreviousDate]
    public DateTime Birthday { get; set; }
    
    [Required]
    [MinLength(5), MaxLength(50)]
    public string Login { get; set; }
    
    [Required]
    [MinLength(8), MaxLength(256)]
    public string Password { get; set; }
    
    [Required]
    [Range(0, Int32.MaxValue)]
    public double? BonusPoints { get; set; }
    
    public virtual ICollection<BookingDb> Bookings { get; set; }      
}
