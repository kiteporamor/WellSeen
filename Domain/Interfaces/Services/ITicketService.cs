using Domain.Models;

namespace Domain.Interfaces.Services;

public interface ITicketService
{
    Task<Ticket> AddTicketAsync(Ticket ticket);
    Task<Ticket?> GetTicketByIdAsync(Guid id);
    Task<Ticket?> GetTicketBySessionSeatIdAsync(Guid sessionSeatId);
    Task<IEnumerable<Ticket>> GetTicketsBySessionIdAsync(Guid sessionId);
    Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(Guid userId);
    Task<Ticket> UpdateTicketAsync(Ticket ticket);
    Task DeleteTicketAsync(Guid id);
}