using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using Domain.Enums;

namespace DataAccess.Models;

public class MovieDb
{
    internal MovieDb() { }

    public MovieDb(Guid id, string title, string director, double rating,
        AgeLimitEnum ageLimit, string genre, string description, int duration)
    {
        Id = id;
        Title = title;
        Director = director;
        Rating = rating;
        AgeLimit = ageLimit;
        Genre = genre;
        Description = description;
        Duration = duration;
    }

    public Guid Id { get; set; }

    [Required] 
    [MaxLength(256)] 
    public string Title { get; set; }

    [Required] 
    [MaxLength(256)] 
    public string Director { get; set; }

    [Required]
    [Range(0, 10)]
    public double Rating { get; set; }
    
    [Required]
    [EnumDataType(typeof(AgeLimitEnum))]
    public AgeLimitEnum AgeLimit { get; set; }

    [Required] 
    [MaxLength(100)] 
    public string Genre { get; set; }

    [Required] 
    public string Description { get; set; }

    [Required]
    [Range(0, int.MaxValue)] 
    public int Duration { get; set; }

    public virtual SessionDb Session { get; set; }
}
