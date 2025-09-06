using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class HallService : IHallService
{
    private readonly IHallRepository _hallRepository;
    private readonly ILogger<HallService> _logger;

    public HallService(
        IHallRepository hallRepository,
        ILogger<HallService> logger)
    {
        _hallRepository = hallRepository;
        _logger = logger;
    }

    public async Task<Hall> AddHallAsync(Hall hall)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(hall.Title))
                throw new HallServiceException("Title cannot be empty");

            if (hall.RowAmount <= 0)
                throw new HallServiceException("Row amount must be positive");
            
            if (hall.RowLength <= 0)
                throw new HallServiceException("Row length must be positive");

            var createdHall = await _hallRepository.AddAsync(hall);
            _logger.LogInformation("Hall with ID {HallId} created successfully", createdHall.Id);
            return createdHall;
        }
        catch (HallServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating hall");
            throw new HallServiceException("Failed to create hall", ex);
        }
    }

    public async Task<Hall?> GetHallByIdAsync(Guid id)
    {
        try
        {
            var hall = await _hallRepository.GetByIdAsync(id);
            if (hall == null)
            {
                throw new HallServiceException($"Hall with ID {id} not found");
            }
            return hall;
        }
        catch (HallServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hall by ID {HallId}", id);
            throw new HallServiceException($"Failed to get hall with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Hall>> GetHallsByCinemaIdAsync(Guid cinemaId)
    {
        try
        {
            var halls = await _hallRepository.GetByCinemaIdAsync(cinemaId);
            _logger.LogTrace("Retrieved {Count} halls for cinema {CinemaId}", halls.Count(), cinemaId);
            return halls;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting halls for cinema {CinemaId}", cinemaId);
            throw new HallServiceException($"Failed to get halls for cinema {cinemaId}", ex);
        }
    }

    public async Task<IEnumerable<Hall>> GetAllHallsAsync()
    {
        try
        {
            var halls = await _hallRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} halls", halls.Count());
            return halls;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all halls");
            throw new HallServiceException("Failed to get all halls", ex);
        }
    }

    public async Task<Hall> UpdateHallAsync(Hall hall)
    {
        try
        {
            var existingHall = await _hallRepository.GetByIdAsync(hall.Id);
            if (existingHall == null)
            {
                throw new HallServiceException($"Hall with ID {hall.Id} not found");
            }

            if (string.IsNullOrWhiteSpace(hall.Title))
                throw new HallServiceException("Title cannot be empty");

            if (hall.RowAmount <= 0)
                throw new HallServiceException("Row amount must be positive");
            
            if (hall.RowLength <= 0)
                throw new HallServiceException("Row length must be positive");

            var updatedHall = await _hallRepository.UpdateAsync(hall);
            _logger.LogInformation("Hall with ID {HallId} updated successfully", hall.Id);
            return updatedHall;
        }
        catch (HallServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating hall with ID {HallId}", hall.Id);
            throw new HallServiceException($"Failed to update hall with ID {hall.Id}", ex);
        }
    }

    public async Task DeleteHallAsync(Guid id)
    {
        try
        {
            var existingHall = await _hallRepository.GetByIdAsync(id);
            if (existingHall == null)
            {
                throw new HallServiceException($"Hall with ID {id} not found");
            }

            await _hallRepository.RemoveAsync(id);
            _logger.LogInformation("Hall with ID {HallId} deleted successfully", id);
        }
        catch (HallServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting hall with ID {HallId}", id);
            throw new HallServiceException($"Failed to delete hall with ID {id}", ex);
        }
    }
}
