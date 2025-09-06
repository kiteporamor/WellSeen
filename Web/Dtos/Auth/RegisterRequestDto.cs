namespace Web.Dtos.Auth;

public class RegisterRequestDto
{
    public string Name { get; set; }
    public DateTime Birthday { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
}