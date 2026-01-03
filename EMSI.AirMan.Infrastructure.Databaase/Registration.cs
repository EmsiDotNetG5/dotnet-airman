using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.Databaase.Bookings;
using EMSI.AirMan.Infrastructure.Databaase.Flights;
using EMSI.AirMan.Infrastructure.Databaase.PassengerDetails;
using EMSI.AirMan.Infrastructure.Databaase.Passengers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EMSI.AirMan.Infrastructure.Databaase;

public static class Registration
{
    public static IServiceCollection AddDatabaseDependencies(this IServiceCollection services, string connectionString)
    {
        //Repositories
        services.AddScoped<IFlightsRepository, FlightsRepository>();
        services.AddScoped<IPassengersRepository, PassengersRepository>();
        services.AddScoped<IBookingsRepository, BookingRepository>();
        services.AddScoped<IPassengerDetailsRepository, PassengerDetailsRepository>();
        
        //UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>(provider => provider.GetRequiredService<UnitOfWork>());

        //DbContext
        services.AddDbContext<UnitOfWork>(options => options.UseNpgsql(connectionString));
        return services;
    }

}