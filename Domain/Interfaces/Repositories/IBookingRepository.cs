using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface IBookingRepository
{
    Task<Booking> AddAsync(BookTicketParams booking);
    Task<Booking?> GetByIdAsync(Guid id);
    Task<IEnumerable<Booking?>> GetByUserIdAsync(Guid userId);
    Task<BookingView?> GetDetailedByIdAsync(Guid id);
    Task<IEnumerable<BookingView?>> GetAllDetailedByUserIdAsync(Guid userId);
    Task<IEnumerable<Booking?>> GetAllAsync();
    Task<Booking> UpdateAsync(Booking booking);
    Task RemoveAsync(Guid id);
}