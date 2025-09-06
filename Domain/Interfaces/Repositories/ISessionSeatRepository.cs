using Domain.Enums;
using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface ISessionSeatRepository
{
    Task<SessionSeat> AddAsync(SessionSeat sessionSeat);
    Task<SessionSeat?> GetByIdAsync(Guid id);
    Task<IEnumerable<SessionSeat>> GetBySessionIdAsync(Guid sessionId);
    Task<IEnumerable<SessionSeat>> GetBySeatIdAsync(Guid seatId);
    Task<SessionSeat> UpdateStatusAsync(Guid id, SessionSeatStatusEnum status);
    Task RemoveAsync(Guid id);
}
