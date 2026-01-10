using Microsoft.AspNetCore.Mvc;

namespace EMSI.AirMan.WebAPI.Controllers;

public class ControllerBase : Controller
{
    protected IActionResult OkEncapsulated<T>(T result, int? totalItems = null)
    {
        return Ok(new 
        {
            Result = result,
            TotalItems = totalItems
        });
    }
}