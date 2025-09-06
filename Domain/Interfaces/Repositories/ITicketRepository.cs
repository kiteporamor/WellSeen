using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<Ticket> AddAsync(Ticket ticket);
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<Ticket?> GetBySessionSeatIdAsync(Guid sessionSeatId);
    Task<IEnumerable<Ticket>> GetBySessionIdAsync(Guid sessionId);
    Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId);
    Task<Ticket> UpdateAsync(Ticket ticket);
    Task RemoveAsync(Guid id);
}