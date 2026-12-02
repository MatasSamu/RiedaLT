using Microsoft.AspNetCore.Mvc;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "OK",
            message = "RiedaLT API veikia"
        });
    }
}