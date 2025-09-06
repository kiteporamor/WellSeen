using Domain.Models;

namespace Domain.Interfaces.Services;

public interface ISessionService
{
    Task<Session> AddSessionAsync(Session session);
    Task<Session?> GetSessionByIdAsync(Guid id);
    Task<IEnumerable<Session>> GetSessionsByMovieIdAsync(Guid movieId);
    Task<IEnumerable<Session>> GetSessionsByHallIdAsync(Guid hallId);
    Task<IEnumerable<Session>> GetAllSessionsAsync();
    Task<List<SessionDetailed>> GetAllSessionsDetailedAsync();
    Task<IEnumerable<SessionDetailed>> GetFilteredSessionsDetailedAsync(SessionFilter filter);
    Task<Session> UpdateSessionAsync(Session session);
    Task DeleteSessionAsync(Guid id);
}