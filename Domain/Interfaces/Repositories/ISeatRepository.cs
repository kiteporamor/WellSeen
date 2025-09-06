using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface ISeatRepository
{
    Task<Seat> AddAsync(Seat seat);
    Task<Seat?> GetByIdAsync(Guid id);
    Task<IEnumerable<Seat>> GetByHallIdAsync(Guid hallId);
    Task<IEnumerable<Seat>> GetAllAsync();
    Task<Seat> UpdateAsync(Seat seat);
    Task RemoveAsync(Guid id);
}