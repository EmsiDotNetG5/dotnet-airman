using EMSI.AirMan.Domain.Models;

namespace EMSI.AirMan.Domain.Abstractions;

public interface IPassengersService
{
    Task AddPassengerAsync(Passenger passenger);
    Task<Passenger> GetByIdAsync(Guid passengerId);
}