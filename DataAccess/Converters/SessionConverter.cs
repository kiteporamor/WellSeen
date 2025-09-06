using DataAccess.Models;
using Domain.Models;

namespace DataAccess.Converters;

public static class SessionConverter
{
    public static SessionDb ToDb(this Session session) => new(
        session.Id,
        session.HallId,
        session.MovieId,
        session.StartTime
    );

    public static Session ToDomain(this SessionDb sessionDb) => new()
    {
        Id = sessionDb.Id,
        HallId = sessionDb.HallId,
        MovieId = sessionDb.MovieId,
        StartTime = sessionDb.StartTime
    };
}