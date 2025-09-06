using Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services;

public static class ServicesExtension
{
    public static void AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfig>(configuration.GetSection("Jwt"));
        services.AddSingleton<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher>(new BCryptPasswordHasher(workFactor: 12));
        
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IBookingHistoryService, BookingHistoryService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ICinemaService, CinemaService>();
        services.AddScoped<IHallService, HallService>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<ISessionSeatService, SessionSeatService>();
    }
}
