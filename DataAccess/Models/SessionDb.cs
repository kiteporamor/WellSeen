using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using System.Collections.Generic;

namespace DataAccess.Models;

public class SessionDb
{
    internal SessionDb() { }
    
    public SessionDb(Guid id, Guid hallId, Guid movieId, DateTime startTime)
    {
        Id = id;
        HallId = hallId;
        MovieId = movieId;
        StartTime = startTime;
    }
    
    public Guid Id { get; set; }
    
    [Required]
    public Guid HallId { get; set; }
    
    [Required]
    public Guid MovieId { get; set; }
    
    [Required]
    [FutureDate]
    public DateTime StartTime { get; set; }
    
    public virtual MovieDb Movie { get; set; }                    
    public virtual BookingHistoryDb BookingHistory { get; set; }  
    public virtual HallDb Hall { get; set; }                     
    public virtual ICollection<SessionSeatDb> SessionSeats { get; set; }
    public virtual ICollection<TicketDb> Tickets { get; set; } = new List<TicketDb>();
}
