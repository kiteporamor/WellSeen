using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface ISessionRepository
{
    Task<Session> AddAsync(Session session);
    Task<Session?> GetByIdAsync(Guid id);
    Task<IEnumerable<Session>> GetByMovieIdAsync(Guid movieId);
    Task<IEnumerable<Session>> GetByHallIdAsync(Guid hallId);
    Task<IEnumerable<Session>> GetAllAsync();
    Task<IEnumerable<Session>> GetFilteredAsync(IEnumerable<Guid>? movieIds = null,
        IEnumerable<Guid>? hallIds = null, DateTime? date = null);
    Task<Session> UpdateAsync(Session session);
    Task RemoveAsync(Guid id);
}