using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = new List<ResponseUser>
        {
            new() { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new() { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com" }
        };

        return Ok(users);
    }
}