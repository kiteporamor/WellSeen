using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Hall
{
    public Hall() { }
    
    public Hall(Guid id, Guid cinemaId, string title, int rowAmount, int rowLength)
    {
        Id = id;
        CinemaId = cinemaId;
        Title = title;
        RowAmount = rowAmount;
        RowLength = rowLength;
    }
    
    public Guid Id { get; set; }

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