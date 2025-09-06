using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Seat
{
    public Seat() { }
    
    public Seat(Guid id, Guid hallId, int rowNumber, int seatNumber)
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
}