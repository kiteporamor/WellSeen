using Domain.Models;

namespace Domain.Interfaces.Repositories;

public interface IMovieRepository
{
    Task<Movie> AddAsync(Movie movie);
    Task<Movie?> GetByIdAsync(Guid id);
    Task<IEnumerable<Movie>> GetByGenreAsync(string genre);
    Task<IEnumerable<Movie>> GetAllAsync();
    Task<Movie> UpdateAsync(Movie movie);
    Task RemoveAsync(Guid id);
}