using Domain.Models;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BookingHistoryService : IBookingHistoryService
{
    private readonly IBookingHistoryRepository _repository;
    private readonly ILogger<BookingHistoryService> _logger;

    public BookingHistoryService(
        IBookingHistoryRepository repository,
        ILogger<BookingHistoryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<BookingHistory> AddHistoryRecordAsync(BookingHistory history)
    {
        try
        {
            if (history.OldStatus == history.NewStatus)
            {
                throw new BookingHistoryServiceException(
                    "Old and new statuses must be different");
            }

            var result = await _repository.AddAsync(history);
            _logger.LogInformation("Added booking history record. ID: {Id}", result.Id);
            return result;
        }
        catch (BookingHistoryServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding booking history record");
            throw new BookingHistoryServiceException("Failed to add booking history record", ex);
        }
    }

    public async Task<BookingHistory?> GetHistoryRecordByIdAsync(Guid id)
    {
        try
        {
            var record = await _repository.GetByIdAsync(id);
            if (record == null)
            {
                _logger.LogTrace("Booking history record not found. ID: {Id}", id);
                return null;
            }
            return record;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history record. ID: {Id}", id);
            throw new BookingHistoryServiceException(
                $"Failed to get booking history record {id}", ex);
        }
    }

    public async Task<IEnumerable<BookingHistory>> GetHistoryBySessionAsync(Guid sessionId)
    {
        try
        {
            var records = await _repository.GetBySessionIdAsync(sessionId);
            _logger.LogTrace("Retrieved {Count} history records for session {SessionId}", 
                records.Count(), sessionId);
            return records;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history for session {SessionId}", sessionId);
            throw new BookingHistoryServiceException(
                $"Failed to get booking history for session {sessionId}", ex);
        }
    }
    
    public async Task<IEnumerable<BookingHistory>> GetHistoryByBookingAsync(Guid bookingId)
    {
        try
        {
            var records = await _repository.GetByBookingIdAsync(bookingId);
            _logger.LogTrace("Retrieved {Count} history records for booking {BookingId}", 
                records.Count(), bookingId);
            return records;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking history for booking {BookingId}", bookingId);
            throw new BookingHistoryServiceException(
                $"Failed to get booking history for booking {bookingId}", ex);
        }
    }
    
    public async Task<IEnumerable<BookingHistory>> GetAllHistoryRecordsAsync()
    {
        try
        {
            var records = await _repository.GetAllAsync();
            _logger.LogTrace("Retrieved all booking history records. Count: {Count}", records.Count());
            return records;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all booking history records");
            throw new BookingHistoryServiceException("Failed to get all booking history records", ex);
        }
    }

    public async Task DeleteHistoryRecordAsync(Guid id)
    {
        try
        {
            var existingRecord = await _repository.GetByIdAsync(id);
            if (existingRecord == null)
            {
                throw new BookingHistoryServiceException(
                    $"Booking history record {id} not found");
            }

            await _repository.RemoveAsync(id);
            _logger.LogInformation("Deleted booking history record. ID: {Id}", id);
        }
        catch (BookingHistoryServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking history record. ID: {Id}", id);
            throw new BookingHistoryServiceException(
                $"Failed to delete booking history record {id}", ex);
        }
    }
}
