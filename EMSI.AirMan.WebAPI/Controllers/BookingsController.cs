using EMSI.AirMan.Domain.Abstractions;
using EMSI.AirMan.Domain.Models;
using EMSI.AirMan.Presentation.DTO;
using Microsoft.AspNetCore.Mvc;
using MapsterMapper;

namespace EMSI.AirMan.WebAPI.Controllers;

[Route("[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingsService _bookingsService;
    private readonly IMapper _mapper;
    
    public BookingsController(IBookingsService bookingsService, IMapper mapper)
    {
        _bookingsService = bookingsService;
        _mapper = mapper;
    }
    
    [HttpPost]
    public async Task<IActionResult> BookFlightAsync([FromBody]BookingDto booking)
    {
        await _bookingsService.BookFlightAsync(_mapper.Map<Booking>(booking));
        return Ok();
    }
}