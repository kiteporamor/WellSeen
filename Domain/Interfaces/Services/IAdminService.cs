using Domain.Models;

namespace Domain.Interfaces.Services; 

public interface IAdminService
{
    Task<Admin> CreateAdminAsync(Admin admin);
    Task<Admin> GetAdminByIdAsync(Guid id);
    Task<Admin> GetAdminByLoginAsync(string login);
    Task<IEnumerable<Admin>> GetAllAdminsAsync();
    Task<Admin> UpdateAdminAsync(Admin admin);
    Task DeleteAdminAsync(Guid id);
}