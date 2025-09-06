using Domain.Enums;

namespace Web.Dtos;

public class MovieResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Director { get; set; }
    public double Rating { get; set; }
    public int AgeLimit { get; set; }
    public string Genre { get; set; }
    public string Description { get; set; }
    public int Duration { get; set; }
}
