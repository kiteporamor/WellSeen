namespace Web.Dtos;

public class SeatResponseDto
{
    public Guid Id { get; set; }
    public Guid HallId { get; set; }
    public int RowNumber { get; set; }
    public int SeatNumber { get; set; }
}