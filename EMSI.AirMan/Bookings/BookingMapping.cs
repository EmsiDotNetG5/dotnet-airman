using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Infrastructure.DAO;
using Mapster;

namespace EMSI.AirMan.Bookings;

public class BookingMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Booking, BookingDao>()
            .Map(dest => dest.FlightId, src => src.Flight.Id)
            .Map(dest => dest.PassengerId, src => src.Passenger.Id);
        
        config.NewConfig<BookingDao, Booking>();
    }
}