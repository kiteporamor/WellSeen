using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Cinema
{
    public Cinema() { }
    
    public Cinema(Guid id, string title, string address)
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
}