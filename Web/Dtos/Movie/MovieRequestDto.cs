using System.ComponentModel.DataAnnotations;
using Domain.Attributes;
using Domain.Enums;

public class MovieRequestDto
{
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
    [Range(1, int.MaxValue)]
    public int Duration { get; set; }
}