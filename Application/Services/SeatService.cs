using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class SeatService : ISeatService
{
    private readonly ISeatRepository _seatRepository;
    private readonly ILogger<SeatService> _logger;

    public SeatService(
        ISeatRepository seatRepository,
        ILogger<SeatService> logger)
    {
        _seatRepository = seatRepository;
        _logger = logger;
    }

    public async Task<Seat> AddSeatAsync(Seat seat)
    {
        try
        {
            ValidateSeat(seat);

            var existingSeats = await _seatRepository.GetByHallIdAsync(seat.HallId);
            if (existingSeats.Any(s => s.RowNumber == seat.RowNumber && s.SeatNumber == seat.SeatNumber))
            {
                throw new SeatServiceException("Seat with this row and number already exists in this hall");
            }

            var createdSeat = await _seatRepository.AddAsync(seat);
            _logger.LogInformation("Seat with ID {SeatId} created successfully", createdSeat.Id);
            return createdSeat;
        }
        catch (SeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating seat");
            throw new SeatServiceException("Failed to create seat", ex);
        }
    }

    public async Task<Seat?> GetSeatByIdAsync(Guid id)
    {
        try
        {
            var seat = await _seatRepository.GetByIdAsync(id);
            if (seat == null)
            {
                throw new SeatServiceException($"Seat with ID {id} not found");
            }
            return seat;
        }
        catch (SeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seat by ID {SeatId}", id);
            throw new SeatServiceException($"Failed to get seat with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Seat>> GetSeatsByHallIdAsync(Guid hallId)
    {
        try
        {
            var seats = await _seatRepository.GetByHallIdAsync(hallId);
            _logger.LogTrace("Retrieved {Count} seats for hall {HallId}", seats.Count(), hallId);
            return seats;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seats for hall {HallId}", hallId);
            throw new SeatServiceException($"Failed to get seats for hall {hallId}", ex);
        }
    }

    public async Task<IEnumerable<Seat>> GetAllSeatsAsync()
    {
        try
        {
            var seats = await _seatRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} seats", seats.Count());
            return seats;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all seats");
            throw new SeatServiceException("Failed to get all seats", ex);
        }
    }

    public async Task<Seat> UpdateSeatAsync(Seat seat)
    {
        try
        {
            var existingSeat = await _seatRepository.GetByIdAsync(seat.Id);
            if (existingSeat == null)
            {
                throw new SeatServiceException($"Seat with ID {seat.Id} not found");
            }

            ValidateSeat(seat);

            var updatedSeat = await _seatRepository.UpdateAsync(seat);
            _logger.LogInformation("Seat with ID {SeatId} updated successfully", seat.Id);
            return updatedSeat;
        }
        catch (SeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating seat with ID {SeatId}", seat.Id);
            throw new SeatServiceException($"Failed to update seat with ID {seat.Id}", ex);
        }
    }

    public async Task DeleteSeatAsync(Guid id)
    {
        try
        {
            var existingSeat = await _seatRepository.GetByIdAsync(id);
            if (existingSeat == null)
            {
                throw new SeatServiceException($"Seat with ID {id} not found");
            }

            await _seatRepository.RemoveAsync(id);
            _logger.LogInformation("Seat with ID {SeatId} deleted successfully", id);
        }
        catch (SeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting seat with ID {SeatId}", id);
            throw new SeatServiceException($"Failed to delete seat with ID {id}", ex);
        }
    }

    private void ValidateSeat(Seat seat)
    {
        if (seat.RowNumber <= 0)
            throw new SeatServiceException("Row number must be positive");

        if (seat.SeatNumber <= 0)
            throw new SeatServiceException("Seat number must be positive");
    }
}
