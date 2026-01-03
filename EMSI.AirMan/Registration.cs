using EMSI.AirMan.Bookings;
using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Flights;
using EMSI.AirMan.Passengers;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace EMSI.AirMan;

public static class Registration
{
    public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
    {
        //services
        services.AddScoped<IPassengersService, PassengersService>();
        services.AddScoped<IBookingsService, BookingsService>();
        services.AddScoped<IFlightsService, FlightsService>();

        //mapper
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(Registration).Assembly);

        services.AddSingleton(config);
        services.AddScoped<IMapper, Mapper>();
        
        return services;
    }
}