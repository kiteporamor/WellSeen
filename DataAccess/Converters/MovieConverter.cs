using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class MovieConverter
{
    public static MovieDb ToDb(this Movie movie) => new(
        movie.Id,
        movie.Title,
        movie.Director,
        movie.Rating,
        movie.AgeLimit,
        movie.Genre,
        movie.Description,
        movie.Duration
    );

    public static Movie ToDomain(this MovieDb movieDb) => new()
    {
        Id = movieDb.Id,
        Title = movieDb.Title,
        Director = movieDb.Director,
        Rating = movieDb.Rating,
        AgeLimit = movieDb.AgeLimit,
        Genre = movieDb.Genre,
        Description = movieDb.Description,
        Duration = movieDb.Duration
    };
}