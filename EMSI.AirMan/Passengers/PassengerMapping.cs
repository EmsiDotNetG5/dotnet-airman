using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Infrastructure.DAO;
using Mapster;

namespace EMSI.AirMan.Passengers;

public class PassengerMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<PassengerDao, Passenger>();
        config.NewConfig<Passenger, PassengerDao>();
    }
}