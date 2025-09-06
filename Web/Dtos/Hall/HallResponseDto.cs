namespace Web.Dtos;

public class HallResponseDto
{
    public Guid Id { get; set; }
    public Guid CinemaId { get; set; }
    public string Title { get; set; }
    public int RowAmount { get; set; }
    public int RowLength { get; set; }
}