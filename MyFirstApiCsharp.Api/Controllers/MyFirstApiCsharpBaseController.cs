using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class MyFirstApiCsharpBaseController : ControllerBase
{
    protected string GetCustomKey()
    {
        return Request.Headers["Custom-Key"].ToString();
    }

    [HttpGet("health")]
    public async Task<IActionResult> HealthCheck()
    {
        return Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.Now
        });
    }
}