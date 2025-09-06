using Domain.Models;

namespace Domain.Interfaces.Services;

public interface ICinemaService
{
    Task<Cinema> AddCinemaAsync(Cinema cinema);
    Task<Cinema?> GetCinemaByIdAsync(Guid id);
    Task<IEnumerable<Cinema>> GetAllCinemasAsync();
    Task<Cinema> UpdateCinemaAsync(Cinema ciname);
    Task DeleteCinemaAsync(Guid id);
}