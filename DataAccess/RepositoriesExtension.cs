using DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Domain.Interfaces.Repositories;

namespace DataAccess;

public static class RepositoriesExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddTransient<IAdminRepository, AdminRepository>();
        services.AddTransient<IBookingRepository, BookingRepository>();
        services.AddTransient<IBookingHistoryRepository, BookingHistoryRepository>();
        services.AddTransient<ICinemaRepository, CinemaRepository>();
        services.AddTransient<IHallRepository, HallRepository>();
        services.AddTransient<IMovieRepository, MovieRepository>();
        services.AddTransient<ISeatRepository, SeatRepository>();
        services.AddTransient<ISessionRepository, SessionRepository>();
        services.AddTransient<ISessionSeatRepository, SessionSeatRepository>();
        services.AddTransient<ITicketRepository, TicketRepository>();
        services.AddTransient<IUserRepository, UserRepository>();
        return services;
    }
}
