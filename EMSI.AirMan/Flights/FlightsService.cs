using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Infrastructure.Abstractions;
using MapsterMapper;

namespace EMSI.AirMan.Flights;

internal class FlightsService : IFlightsService
{
    private readonly IFlightsRepository _repository;
    private readonly IMapper _mapper;
    
    public FlightsService(IFlightsRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    
    public async Task<IReadOnlyCollection<Flight>> SearchFlightsAsync(string departureFrom, string arrivalTo, DateOnly departureDate, DateOnly? returnDate,
        bool directFlightOnly)
    {
        var departureDateTime = departureDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var query = _repository.GetAllQueryable()
            .Where(f => f.DepartureFrom == departureFrom
                        && f.ArrivalTo == arrivalTo
                        && f.DepartureDate.Date == departureDateTime);
        
        if (directFlightOnly)
            query = query.Where(f => f.DirectFlight);

        var flights = await query.ToAsyncEnumerable().ToListAsync();
        var departureOnlyFlights = flights.Select(f => _mapper.Map<Flight>(f)).ToList();

        if (returnDate.HasValue)
        {
            var returnFlights = await SearchFlightsAsync(arrivalTo, departureFrom, returnDate.Value, returnDate:null, directFlightOnly); 
            departureOnlyFlights.AddRange(returnFlights);
        }

        return departureOnlyFlights;
    }
}