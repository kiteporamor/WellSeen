using System.ComponentModel.DataAnnotations;
using Domain.Attributes;

namespace Domain.Models;

public class Session
{
    public Session() { }
    
    public Session(Guid id, Guid hallId, Guid movieId, DateTime startTime)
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
}