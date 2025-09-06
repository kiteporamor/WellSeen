using Domain.Models;

namespace Domain.Interfaces.Services;

public interface IHallService
{
    Task<Hall> AddHallAsync(Hall hall);
    Task<Hall?> GetHallByIdAsync(Guid id);
    Task<IEnumerable<Hall>> GetHallsByCinemaIdAsync(Guid cinemaId);
    Task<IEnumerable<Hall>> GetAllHallsAsync();
    Task<Hall> UpdateHallAsync(Hall hall);
    Task DeleteHallAsync(Guid id);
}