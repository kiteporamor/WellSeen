using Domain.Enums;
using Domain.Models;

namespace Domain.Interfaces.Services;

public interface ISessionSeatService
{
    Task<SessionSeat> AddSessionSeatAsync(SessionSeat sessionSeat);
    Task<SessionSeat?> GetSessionSeatByIdAsync(Guid id);
    Task<IEnumerable<SessionSeat>> GetSessionSeatsBySessionIdAsync(Guid sessionId);
    Task<IEnumerable<SessionSeat>> GetSessionSeatsBySeatIdAsync(Guid seatId);
    Task<SessionSeat> UpdateSessionSeatStatusAsync(Guid id, SessionSeatStatusEnum status);
    Task DeleteSessionSeatAsync(Guid id);
}