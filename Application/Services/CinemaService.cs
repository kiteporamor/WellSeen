using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CinemaService : ICinemaService
{
    private readonly ICinemaRepository _cinemaRepository;
    private readonly ILogger<CinemaService> _logger;

    public CinemaService(
        ICinemaRepository cinemaRepository,
        ILogger<CinemaService> logger)
    {
        _cinemaRepository = cinemaRepository;
        _logger = logger;
    }

    public async Task<Cinema> AddCinemaAsync(Cinema cinema)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(cinema.Title))
                throw new CinemaServiceException("Title cannot be empty");

            if (string.IsNullOrWhiteSpace(cinema.Address))
                throw new CinemaServiceException("Address cannot be empty");

            var createdCinema = await _cinemaRepository.AddAsync(cinema);
            _logger.LogInformation("Cinema with ID {CinemaId} created successfully", createdCinema.Id);
            return createdCinema;
        }
        catch (CinemaServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating cinema");
            throw new CinemaServiceException("Failed to create cinema", ex);
        }
    }

    public async Task<Cinema?> GetCinemaByIdAsync(Guid id)
    {
        try
        {
            var cinema = await _cinemaRepository.GetByIdAsync(id);
            if (cinema == null)
            {
                throw new CinemaServiceException($"Cinema with ID {id} not found");
            }
            return cinema;
        }
        catch (CinemaServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cinema by ID {CinemaId}", id);
            throw new CinemaServiceException($"Failed to get cinema with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Cinema>> GetAllCinemasAsync()
    {
        try
        {
            var cinemas = await _cinemaRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} cinemas", cinemas.Count());
            return cinemas;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all cinemas");
            throw new CinemaServiceException("Failed to get all cinemas", ex);
        }
    }

    public async Task<Cinema> UpdateCinemaAsync(Cinema cinema)
    {
        try
        {
            var existingCinema = await _cinemaRepository.GetByIdAsync(cinema.Id);
            if (existingCinema == null)
            {
                throw new CinemaServiceException($"Cinema with ID {cinema.Id} not found");
            }

            if (string.IsNullOrWhiteSpace(cinema.Title))
                throw new CinemaServiceException("Title cannot be empty");

            if (string.IsNullOrWhiteSpace(cinema.Address))
                throw new CinemaServiceException("Address cannot be empty");

            var updatedCinema = await _cinemaRepository.UpdateAsync(cinema);
            _logger.LogInformation("Cinema with ID {CinemaId} updated successfully", cinema.Id);
            return updatedCinema;
        }
        catch (CinemaServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cinema with ID {CinemaId}", cinema.Id);
            throw new CinemaServiceException($"Failed to update cinema with ID {cinema.Id}", ex);
        }
    }

    public async Task DeleteCinemaAsync(Guid id)
    {
        try
        {
            var existingCinema = await _cinemaRepository.GetByIdAsync(id);
            if (existingCinema == null)
            {
                throw new CinemaServiceException($"Cinema with ID {id} not found");
            }

            await _cinemaRepository.RemoveAsync(id);
            _logger.LogInformation("Cinema with ID {CinemaId} deleted successfully", id);
        }
        catch (CinemaServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting cinema with ID {CinemaId}", id);
            throw new CinemaServiceException($"Failed to delete cinema with ID {id}", ex);
        }
    }
}
