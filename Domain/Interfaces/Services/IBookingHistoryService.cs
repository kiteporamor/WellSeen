using Domain.Models;

namespace Domain.Interfaces.Services;

public interface IBookingHistoryService
{
    Task<BookingHistory> AddHistoryRecordAsync(BookingHistory history);
    Task<BookingHistory?> GetHistoryRecordByIdAsync(Guid id);
    Task<IEnumerable<BookingHistory>> GetHistoryBySessionAsync(Guid sessionId);
    Task<IEnumerable<BookingHistory>> GetHistoryByBookingAsync(Guid bookingId);
    Task<IEnumerable<BookingHistory>> GetAllHistoryRecordsAsync();
    Task DeleteHistoryRecordAsync(Guid id);
}