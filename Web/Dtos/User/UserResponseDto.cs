namespace Web.Dtos;

public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public DateTime Birthday { get; set; }
    public string Login { get; set; }
    public double BonusPoints { get; set; }
}
