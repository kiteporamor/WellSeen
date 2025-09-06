using Domain.Models;

namespace Domain.Interfaces.Services;

public interface IUserService
{
    Task<User> AddUserAsync(User user);
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User?> GetUserByLoginAsync(string login);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> UpdateUserAsync(User user);
    Task<User> UpdateUserBonusesAsync(Guid id, double bonus);
    Task DeleteUserAsync(Guid id);
}