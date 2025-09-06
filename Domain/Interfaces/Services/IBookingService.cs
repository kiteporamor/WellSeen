using Domain.Enums;
using Domain.Models;

namespace Domain.Interfaces.Services;

public interface IBookingService
{
    Task<Booking> AddBookingAsync(BookTicketParams bookParams);
    Task<Booking?> GetBookingByIdAsync(Guid id);
    Task<IEnumerable<Booking>> GetBookingByUserIdAsync(Guid userId);
    Task<IEnumerable<Booking>> GetAllBookingsAsync();
    Task<Booking> UpdateBookingAsync(Booking booking);
    Task<BookingView?> GetDetailedBookingByIdAsync(Guid id);
    Task<IEnumerable<BookingView>> GetDetailedBookingByUserIdAsync(Guid userId);
    Task<Booking> UpdateBookingStatusAsync(Guid id, BookingStatusEnum newStatus);
    Task DeleteBookingAsync(Guid id);
}