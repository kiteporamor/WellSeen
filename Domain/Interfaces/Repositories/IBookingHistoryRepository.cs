using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface IBookingHistoryRepository
{
    Task<BookingHistory> AddAsync(BookingHistory history);
    Task<BookingHistory?> GetByIdAsync(Guid id);
    Task<IEnumerable<BookingHistory>> GetBySessionIdAsync(Guid sessionId);
    Task<IEnumerable<BookingHistory>> GetByBookingIdAsync(Guid bookingId);
    Task<IEnumerable<BookingHistory>> GetAllAsync();
    Task RemoveAsync(Guid id);
}