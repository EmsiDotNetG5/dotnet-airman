using EMSI.AirMan.Domain.Models;

namespace EMSI.AirMan.Domain.Abstractions;

public interface IFlightsService
{ 
    Task<IReadOnlyCollection<Flight>> SearchFlightsAsync(string departureFrom, string arrivalTo, DateOnly departureDate, DateOnly? returnDate, bool directFlightOnly);
}