using Domain.Models;

namespace Domain.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterUserAsync(string name, DateTime birthday, string login, string password);
    Task<AuthResult> AuthenticateUserAsync(string login, string password);
    Task<AuthResult> AuthenticateAdminAsync(string login, string password);
}
