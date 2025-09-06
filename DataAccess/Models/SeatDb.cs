using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DataAccess.Models;

public class SeatDb
{
    internal SeatDb() { }
    
    public SeatDb(Guid id, Guid hallId, int rowNumber, int seatNumber)
    {
        Id = id;
        HallId = hallId;
        RowNumber = rowNumber;
        SeatNumber = seatNumber;
    }
    
    public Guid Id { get; set; }

    [Required] 
    public Guid HallId { get; set; }
    
    [Required] 
    [Range(1, int.MaxValue)]
    public int RowNumber { get; set; }
    
    [Required] 
    [Range(1, int.MaxValue)]
    public int SeatNumber { get; set; }
    
    public virtual HallDb Hall { get; set; }
    public virtual ICollection<SessionSeatDb> SessionSeats { get; set; } = new List<SessionSeatDb>();
}
