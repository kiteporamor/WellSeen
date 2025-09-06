using Domain.Models;

namespace Domain.Interfaces.Services;

public interface ISeatService
{
    Task<Seat> AddSeatAsync(Seat seat);
    Task<Seat?> GetSeatByIdAsync(Guid id);
    Task<IEnumerable<Seat>> GetSeatsByHallIdAsync(Guid hallId);
    Task<IEnumerable<Seat>> GetAllSeatsAsync();
    Task<Seat> UpdateSeatAsync(Seat seat);
    Task DeleteSeatAsync(Guid id);
}