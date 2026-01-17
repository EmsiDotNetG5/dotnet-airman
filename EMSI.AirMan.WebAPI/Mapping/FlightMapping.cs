using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Presentation.DTO;
using Mapster;

namespace EMSI.AirMan.WebAPI.Mapping;

public class FlightMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Flight, FlightDto>();
        config.NewConfig<FlightDto, Flight>();
    }
}