using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface IAdminRepository
{
    Task<Admin> AddAsync(Admin admin);
    Task<Admin?> GetByIdAsync(Guid id);
    Task<Admin?> GetByLoginAsync(string login);
    Task<IEnumerable<Admin>> GetAllAsync();
    Task<Admin> UpdateAsync(Admin admin);
    Task RemoveAsync(Guid id);
}