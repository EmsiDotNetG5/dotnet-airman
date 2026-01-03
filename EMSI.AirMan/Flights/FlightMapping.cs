using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Infrastructure.DAO;
using Mapster;

namespace EMSI.AirMan.Flights;

public class FlightMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Flight, FlightDao>();
        config.NewConfig<FlightDao, Flight>();
    }
}