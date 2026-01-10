using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Presentation.DTO;
using Microsoft.AspNetCore.Mvc;
using MapsterMapper;

namespace EMSI.AirMan.WebAPI.Controllers;

[Route("[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightsService _flightsService;
    private readonly IMapper _mapper;
    
    public FlightsController(IFlightsService flightsService, IMapper mapper)
    {
        _flightsService = flightsService;
        _mapper = mapper;
    }
    
    [HttpPost("search")]
    public async Task<IActionResult> SearchFlightsAsync([FromBody] FlightSearchRequestDto request)
    {
        var flights = await _flightsService.SearchFlightsAsync(
            request.DepartureFrom,
            request.ArrivalTo,
            request.DepartureDate,
            request.ReturnDate,
            request.DirectFlight
        );
        return OkEncapsulated(_mapper.Map<IEnumerable<FlightDto>>(flights));
    }
}