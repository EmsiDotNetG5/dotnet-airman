using Microsoft.AspNetCore.Mvc;

namespace EMSI.AirMan.WebAPI.Controllers;

[Route("[controller]")]
[Route("")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return OkEncapsulated(new
        {
            AppName = "AirMan",
            Description = "Airline booking system",
            Version = "1.0.0",
            CurrentServerTime = DateTime.UtcNow,
            Scope = "FrontOffice, Public"
        });
    }
}