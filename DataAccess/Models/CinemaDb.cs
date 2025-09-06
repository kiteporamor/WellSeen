using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DataAccess.Models;

public class CinemaDb
{
    internal CinemaDb() { }
    
    public CinemaDb(Guid id, string title, string address)
    {
        Id = id;
        Title = title;
        Address = address;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(256)]
    public string Title { get; set; }
    
    [Required]
    [MaxLength(512)]
    public string Address { get; set; }

    public virtual ICollection<HallDb> Halls { get; set; } = new List<HallDb>();
    public virtual ICollection<AdminDb> Admins { get; set; } = new List<AdminDb>();
}
