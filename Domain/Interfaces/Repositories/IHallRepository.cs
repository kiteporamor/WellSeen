using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface IHallRepository
{
    Task<Hall> AddAsync(Hall hall);
    Task<Hall?> GetByIdAsync(Guid id);
    Task<IEnumerable<Hall>> GetByCinemaIdAsync(Guid cinemaId);
    Task<IEnumerable<Hall>> GetAllAsync();
    Task<Hall> UpdateAsync(Hall hall);
    Task RemoveAsync(Guid id);
}