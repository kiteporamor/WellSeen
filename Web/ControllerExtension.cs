using Domain.Models;
using Web.Converters;

namespace Web;

public static class ControllerExtension
{
    public static void AddDtoConverters(this IServiceCollection services)
    {
        services.AddScoped<AdminDtoConverter>();
        services.AddScoped<BookingHistoryDtoConverter>();
        services.AddScoped<BookingDtoConverter>();
        services.AddScoped<BookParamsDtoConverter>();
        services.AddScoped<BookingViewDtoConverter>();
        services.AddScoped<CinemaDtoConverter>();
        services.AddScoped<HallDtoConverter>();
        services.AddScoped<MovieDtoConverter>();
        services.AddScoped<SessionDtoConverter>();
        services.AddScoped<SessionDetailedDtoConverter>();
        services.AddScoped<TicketDtoConverter>();
        services.AddScoped<UserDtoConverter>();
        services.AddScoped<SeatDtoConverter>();
        services.AddScoped<SessionSeatDtoConverter>();
        services.AddScoped<SessionFilterDtoConverter>();
    }
}
