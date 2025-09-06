using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Domain.Enums;

namespace Application.Services;

public class SessionSeatService : ISessionSeatService
{
    private readonly ISessionSeatRepository _sessionSeatRepository;
    private readonly ILogger<SessionSeatService> _logger;

    public SessionSeatService(
        ISessionSeatRepository sessionSeatRepository,
        ILogger<SessionSeatService> logger)
    {
        _sessionSeatRepository = sessionSeatRepository;
        _logger = logger;
    }

    public async Task<SessionSeat> AddSessionSeatAsync(SessionSeat sessionSeat)
    {
        try
        {
            var existingSessionSeats = 
                await _sessionSeatRepository.GetBySessionIdAsync(sessionSeat.SessionId);
            if (existingSessionSeats.Any(ss => ss.SeatId == sessionSeat.SeatId))
            {
                throw new SessionSeatServiceException("This seat is already added to the session");
            }

            var createdSessionSeat = await _sessionSeatRepository.AddAsync(sessionSeat);
            _logger.LogInformation("Session seat with ID {SessionSeatId} created successfully", createdSessionSeat.Id);
            return createdSessionSeat;
        }
        catch (SessionSeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session seat");
            throw new SessionSeatServiceException("Failed to create session seat", ex);
        }
    }

    public async Task<SessionSeat?> GetSessionSeatByIdAsync(Guid id)
    {
        try
        {
            var sessionSeat = await _sessionSeatRepository.GetByIdAsync(id);
            if (sessionSeat == null)
            {
                throw new SessionSeatServiceException($"Session seat with ID {id} not found");
            }
            return sessionSeat;
        }
        catch (SessionSeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seat by ID {SessionSeatId}", id);
            throw new SessionSeatServiceException($"Failed to get session seat with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<SessionSeat>> GetSessionSeatsBySessionIdAsync(Guid sessionId)
    {
        try
        {
            var sessionSeats = await _sessionSeatRepository.GetBySessionIdAsync(sessionId);
            _logger.LogTrace("Retrieved {Count} session seats for session {SessionId}", sessionSeats.Count(), sessionId);
            return sessionSeats;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for session {SessionId}", sessionId);
            throw new SessionSeatServiceException($"Failed to get session seats for session {sessionId}", ex);
        }
    }

    public async Task<IEnumerable<SessionSeat>> GetSessionSeatsBySeatIdAsync(Guid seatId)
    {
        try
        {
            var sessionSeats = await _sessionSeatRepository.GetBySeatIdAsync(seatId);
            _logger.LogTrace("Retrieved {Count} session seats for seat {SeatId}", sessionSeats.Count(), seatId);
            return sessionSeats;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session seats for seat {SeatId}", seatId);
            throw new SessionSeatServiceException($"Failed to get session seats for seat {seatId}", ex);
        }
    }

    public async Task<SessionSeat> UpdateSessionSeatStatusAsync(Guid id, SessionSeatStatusEnum status)
    {
        try
        {
            var existingSessionSeat = await _sessionSeatRepository.GetByIdAsync(id);
            if (existingSessionSeat == null)
            {
                throw new SessionSeatServiceException($"Session seat with ID {id} not found");
            }

            var updatedSessionSeat = await _sessionSeatRepository.UpdateStatusAsync(id, status);
            _logger.LogInformation("Session seat with ID {SessionSeatId} status updated to {Status}", id, status);
            return updatedSessionSeat;
        }
        catch (SessionSeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session seat status with ID {SessionSeatId}", id);
            throw new SessionSeatServiceException($"Failed to update session seat status with ID {id}", ex);
        }
    }

    public async Task DeleteSessionSeatAsync(Guid id)
    {
        try
        {
            var existingSessionSeat = await _sessionSeatRepository.GetByIdAsync(id);
            if (existingSessionSeat == null)
            {
                throw new SessionSeatServiceException($"Session seat with ID {id} not found");
            }

            await _sessionSeatRepository.RemoveAsync(id);
            _logger.LogInformation("Session seat with ID {SessionSeatId} deleted successfully", id);
        }
        catch (SessionSeatServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session seat with ID {SessionSeatId}", id);
            throw new SessionSeatServiceException($"Failed to delete session seat with ID {id}", ex);
        }
    }
}
