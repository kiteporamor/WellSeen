using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface ICinemaRepository
{
    Task<Cinema> AddAsync(Cinema cinema);
    Task<Cinema?> GetByIdAsync(Guid id);
    Task<IEnumerable<Cinema>> GetAllAsync();
    Task<Cinema> UpdateAsync(Cinema cinema);
    Task RemoveAsync(Guid id);
}