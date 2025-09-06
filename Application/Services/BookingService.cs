using Domain.Models;
using Domain.Interfaces;
using Domain.Interfaces.Services;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly ISessionSeatRepository _sessionSeatRepository;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        IBookingRepository bookingRepository,
        ITicketRepository ticketRepository,
        ISessionSeatRepository sessionSeatRepository,
        ILogger<BookingService> logger)
    {
        _bookingRepository = bookingRepository;
        _ticketRepository = ticketRepository;
        _sessionSeatRepository = sessionSeatRepository;
        _logger = logger;
    }

    public async Task<Booking> AddBookingAsync(BookTicketParams bookParams)
    {
        try
        {
            var createdBooking = await _bookingRepository.AddAsync(bookParams);
            _logger.LogInformation("Booking with ID {BookingId} created successfully", createdBooking.Id);
            return createdBooking;
        }
        catch (BookingServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            throw new BookingServiceException("Failed to create booking", ex);
        }
    }

    public async Task<Booking?> GetBookingByIdAsync(Guid id)
    {
        try
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {BookingId} not found", id);
                return null;
            }

            _logger.LogTrace("Booking with ID {BookingId} found", id);
            return booking;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking by ID {BookingId}", id);
            throw new BookingServiceException($"Failed to get booking with ID {id}", ex);
        }
    }
    
    public async Task<BookingView?> GetDetailedBookingByIdAsync(Guid id)
    {
        try
        {
            var booking = await _bookingRepository.GetDetailedByIdAsync(id);
            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {BookingId} not found", id);
                return null;
            }

            _logger.LogTrace("Booking with ID {BookingId} found", id);
            return booking;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking by ID {BookingId}", id);
            throw new BookingServiceException($"Failed to get booking with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Booking>> GetBookingByUserIdAsync(Guid userId)
    {
        try
        {
            var bookings = await _bookingRepository.GetByUserIdAsync(userId);
            _logger.LogTrace("Retrieved {Count} bookings for user ID {UserId}", bookings.Count(), userId);
            return bookings;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user ID {UserId}", userId);
            throw new BookingServiceException($"Failed to get bookings for user ID {userId}", ex);
        }
    }
    
    public async Task<IEnumerable<BookingView>> GetDetailedBookingByUserIdAsync(Guid userId)
    {
        try
        {
            var bookings = await _bookingRepository.GetAllDetailedByUserIdAsync(userId);
            _logger.LogTrace("Retrieved {Count} bookings for user ID {UserId}", bookings.Count(), userId);
            return bookings;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user ID {UserId}", userId);
            throw new BookingServiceException($"Failed to get bookings for user ID {userId}", ex);
        }
    }

    public async Task<IEnumerable<Booking?>> GetAllBookingsAsync()
    {
        try
        {
            var bookings = await _bookingRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} bookings", bookings.Count());
            return bookings;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all bookings");
            throw new BookingServiceException("Failed to get all bookings", ex);
        }
    }

    public async Task<Booking> UpdateBookingAsync(Booking booking)
    {
        try
        {
            var existingBooking = await _bookingRepository.GetByIdAsync(booking.Id);
            if (existingBooking == null)
            {
                throw new BookingServiceException($"Booking with ID {booking.Id} not found");
            }

            if (booking.BookingTime >= DateTime.UtcNow)
            {
                throw new BookingServiceException("Booking time must be in the past");
            }

            var updatedBooking = await _bookingRepository.UpdateAsync(booking);
            _logger.LogInformation("Booking with ID {BookingId} updated successfully", booking.Id);
            return updatedBooking;
        }
        catch (BookingServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with ID {BookingId}", booking.Id);
            throw new BookingServiceException($"Failed to update booking with ID {booking.Id}", ex);
        }
    }
    
    public async Task<Booking> UpdateBookingStatusAsync(Guid id, BookingStatusEnum newStatus)
    {
        try
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new BookingServiceException($"Booking with ID {id} not found");
            }

            if (booking.Status == BookingStatusEnum.Canceled && newStatus == BookingStatusEnum.Active)
            {
                throw new BookingServiceException("Cannot reactivate canceled booking");
            }

            if (booking.Status == BookingStatusEnum.Expired)
            {
                throw new BookingServiceException("Cannot change status of expired booking");
            }

            booking.Status = newStatus;
            return await _bookingRepository.UpdateAsync(booking);
        }
        catch (BookingServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with ID {BookingId}", id);
            throw new BookingServiceException($"Failed to update booking with ID {id}", ex);
        }
    }

    public async Task DeleteBookingAsync(Guid id)
    {
        try
        {
            var existingBooking = await _bookingRepository.GetByIdAsync(id);
            if (existingBooking == null)
            {
                throw new BookingServiceException($"Booking with ID {id} not found");
            }

            await _bookingRepository.RemoveAsync(id);
            _logger.LogInformation("Booking with ID {BookingId} deleted successfully", id);
        }
        catch (BookingServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking with ID {BookingId}", id);
            throw new BookingServiceException($"Failed to delete booking with ID {id}", ex);
        }
    }
}
