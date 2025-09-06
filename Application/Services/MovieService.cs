using Domain.Models;
using Domain.Interfaces.Services;
using Domain.Interfaces.Repositories;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movieRepository;
    private readonly ILogger<MovieService> _logger;

    public MovieService(
        IMovieRepository movieRepository,
        ILogger<MovieService> logger)
    {
        _movieRepository = movieRepository;
        _logger = logger;
    }

    public async Task<Movie> AddMovieAsync(Movie movie)
    {
        try
        {
            var createdMovie = await _movieRepository.AddAsync(movie);
            _logger.LogInformation("Movie with ID {MovieId} created successfully", createdMovie.Id);
            return createdMovie;
        }
        catch (MovieServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating movie");
            throw new MovieServiceException("Failed to create movie", ex);
        }
    }

    public async Task<Movie?> GetMovieByIdAsync(Guid id)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
            {
                throw new MovieServiceException($"Movie with ID {id} not found");
            }
            return movie;
        }
        catch (MovieServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie by ID {MovieId}", id);
            throw new MovieServiceException($"Failed to get movie with ID {id}", ex);
        }
    }

    public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(genre))
                throw new MovieServiceException("Genre cannot be empty");

            var movies = await _movieRepository.GetByGenreAsync(genre);
            _logger.LogTrace("Retrieved {Count} movies for genre {Genre}", movies.Count(), genre);
            return movies;
        }
        catch (MovieServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movies for genre {Genre}", genre);
            throw new MovieServiceException($"Failed to get movies for genre {genre}", ex);
        }
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
    {
        try
        {
            var movies = await _movieRepository.GetAllAsync();
            _logger.LogTrace("Retrieved {Count} movies", movies.Count());
            return movies;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all movies");
            throw new MovieServiceException("Failed to get all movies", ex);
        }
    }

    public async Task<Movie> UpdateMovieAsync(Movie movie)
    {
        try
        {
            var existingMovie = await _movieRepository.GetByIdAsync(movie.Id);
            if (existingMovie == null)
            {
                throw new MovieServiceException($"Movie with ID {movie.Id} not found");
            }

            var updatedMovie = await _movieRepository.UpdateAsync(movie);
            _logger.LogInformation("Movie with ID {MovieId} updated successfully", movie.Id);
            return updatedMovie;
        }
        catch (MovieServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating movie with ID {MovieId}", movie.Id);
            throw new MovieServiceException($"Failed to update movie with ID {movie.Id}", ex);
        }
    }

    public async Task DeleteMovieAsync(Guid id)
    {
        try
        {
            var existingMovie = await _movieRepository.GetByIdAsync(id);
            if (existingMovie == null)
            {
                throw new MovieServiceException($"Movie with ID {id} not found");
            }

            await _movieRepository.RemoveAsync(id);
            _logger.LogInformation("Movie with ID {MovieId} deleted successfully", id);
        }
        catch (MovieServiceException)
        {
            throw;
        }
        catch (PermissionDeniedRepositoryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting movie with ID {MovieId}", id);
            throw new MovieServiceException($"Failed to delete movie with ID {id}", ex);
        }
    }
}
