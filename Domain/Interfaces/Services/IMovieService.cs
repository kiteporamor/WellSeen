namespace Domain.Interfaces.Services;

public interface IMovieService
{
    Task<Movie> AddMovieAsync(Movie movie);
    Task<Movie?> GetMovieByIdAsync(Guid id);
    Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre);
    Task<IEnumerable<Movie>> GetAllMoviesAsync();
    Task<Movie> UpdateMovieAsync(Movie movie);
    Task DeleteMovieAsync(Guid id);
}