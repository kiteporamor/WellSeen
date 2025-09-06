using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IMovieRepository _movieRepository;
    private readonly IHallRepository _hallRepository;
    private readonly ICinemaRepository _cinemaRepository;
    private readonly ILogger<SessionService> _logger;

    public SessionService(
        ISessionRepository sessionRepository, IMovieRepository movieRepository, IHallRepository hallRepository, 
        ICinemaRepository cinemaRepository, ILogger<SessionService> logger)
    {
        _sessionRepository = sessionRepository;
        _movieRepository = movieRepository;
        _hallRepository = hallRepository;
        _cinemaRepository = cinemaRepository;
        _logger = logger;
    }

    public async Task<Session> AddSessionAsync(Session session)
    {
        try
        {
            var existingSessions = await _sessionRepository.GetByHallIdAsync(session.HallId);
            if (existingSessions.Any(s => s.StartTime.Date == session.StartTime.Date))
            {
                throw new SessionServiceException("Session time conflicts with existing sessions in this hall");
            }

            var createdSession = await _sessionRepository.AddAsync(session);
            _logger.LogInformation("Session with ID {SessionId} created successfully", createdSession.Id);
            return createdSession;
        }
        catch (SessionServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            throw new SessionServiceException("Failed to create session", ex);
        }
    }

    public async Task<Session?> GetSessionByIdAsync(Guid id)
    {
        try
        {
            var session = await _sessionRepository.GetByIdAsync(id);
            if (session == null)
            {
                throw new SessionServiceException($"Session with ID {id} not found");
            }
            return session;
        }
        catch (SessionServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session by ID {SessionId}", id);
            throw new SessionServiceException($"Failed to get session with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Session>> GetSessionsByMovieIdAsync(Guid movieId)
    {
        try
        {
            var sessions = await _sessionRepository.GetByMovieIdAsync(movieId);
            _logger.LogTrace("Retrieved {Count} sessions for movie {MovieId}", sessions.Count(), movieId);
            return sessions;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for movie {MovieId}", movieId);
            throw new SessionServiceException($"Failed to get sessions for movie {movieId}", ex);
        }
    }

    public async Task<IEnumerable<Session>> GetSessionsByHallIdAsync(Guid hallId)
    {
        try
        {
            var sessions = await _sessionRepository.GetByHallIdAsync(hallId);
            _logger.LogTrace("Retrieved {Count} sessions for hall {HallId}", sessions.Count(), hallId);
            return sessions;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for hall {HallId}", hallId);
            throw new SessionServiceException($"Failed to get sessions for hall {hallId}", ex);
        }
    }

    public async Task<IEnumerable<Session>> GetAllSessionsAsync()
    {
        try
        {
            var sessions = await _sessionRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} sessions", sessions.Count());
            return sessions;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all sessions");
            throw new SessionServiceException("Failed to get all sessions", ex);
        }
    }
    
    public async Task<List<SessionDetailed>> GetAllSessionsDetailedAsync()
    {
        try
        {
            var sessions = await _sessionRepository.GetAllAsync();
            var result = new List<SessionDetailed>();

            foreach (var session in sessions)
            {
                var movie = await _movieRepository.GetByIdAsync(session.MovieId);
                var hall = await _hallRepository.GetByIdAsync(session.HallId);
            
                if (hall == null)
                {
                    _logger.LogWarning("Hall not found for session {SessionId}", session.Id);
                    continue;
                }
            
                var cinema = await _cinemaRepository.GetByIdAsync(hall.CinemaId);

                if (movie == null || cinema == null)
                {
                    _logger.LogWarning("Incomplete data for session {SessionId}", session.Id);
                    continue;
                }

                result.Add(new SessionDetailed(session, movie, hall, cinema));
            }

            return result;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all detailed sessions");
            throw new SessionServiceException("Failed to get sessions details", ex);
        }
    }
    
    public async Task<IEnumerable<SessionDetailed>> GetFilteredSessionsDetailedAsync(SessionFilter filter)
    {
        try
        {
            var sessions = await _sessionRepository.GetAllAsync();
            var result = new List<SessionDetailed>();

            foreach (var session in sessions)
            {
                var movie = await _movieRepository.GetByIdAsync(session.MovieId);
                var hall = await _hallRepository.GetByIdAsync(session.HallId);
                if (hall == null) continue;

                var cinema = await _cinemaRepository.GetByIdAsync(hall.CinemaId);
                if (movie == null || cinema == null) continue;

                bool matches = true;

                if (!string.IsNullOrWhiteSpace(filter.MovieTitle))
                {
                    matches &= string.Equals(movie.Title, filter.MovieTitle, StringComparison.OrdinalIgnoreCase);
                }

                if (!string.IsNullOrWhiteSpace(filter.CinemaTitle))
                {
                    matches &= string.Equals(cinema.Title, filter.CinemaTitle, StringComparison.OrdinalIgnoreCase);
                }

                if (filter.Date.HasValue)
                {
                    matches &= session.StartTime.Date == filter.Date.Value.Date;
                }

                if (matches)
                {
                    result.Add(new SessionDetailed(session, movie, hall, cinema));
                }
            }

            return result;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting filtered sessions");
            throw new SessionServiceException("Failed to get filtered sessions", ex);
        }
    }
    
    public async Task<Session> UpdateSessionAsync(Session session)
    {
        try
        {
            var existingSession = await _sessionRepository.GetByIdAsync(session.Id);
            if (existingSession == null)
            {
                throw new SessionServiceException($"Session with ID {session.Id} not found");
            }

            var updatedSession = await _sessionRepository.UpdateAsync(session);
            _logger.LogInformation("Session with ID {SessionId} updated successfully", session.Id);
            return updatedSession;
        }
        catch (SessionServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session with ID {SessionId}", session.Id);
            throw new SessionServiceException($"Failed to update session with ID {session.Id}", ex);
        }
    }

    public async Task DeleteSessionAsync(Guid id)
    {
        try
        {
            var existingSession = await _sessionRepository.GetByIdAsync(id);
            if (existingSession == null)
            {
                throw new SessionServiceException($"Session with ID {id} not found");
            }

            await _sessionRepository.RemoveAsync(id);
            _logger.LogInformation("Session with ID {SessionId} deleted successfully", id);
        }
        catch (SessionServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session with ID {SessionId}", id);
            throw new SessionServiceException($"Failed to delete session with ID {id}", ex);
        }
    }
}
