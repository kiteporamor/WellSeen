using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DataAccess.Models;

public class HallDb
{
    internal HallDb() { }
    
    public HallDb(Guid id, Guid cinemaId, string title, int rowAmount, int rowLength)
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
    
    public virtual CinemaDb Cinema { get; set; }
    public virtual ICollection<SeatDb> Seats { get; set; } = new List<SeatDb>();
    public virtual ICollection<SessionDb> Sessions { get; set; } = new List<SessionDb>();
}
