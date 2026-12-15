using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static readonly List<ResponseUser> Users =
    [
        new() { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
        new() { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com" }
    ];


    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseUser>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult GetUsers()
    {
        return Ok(Users);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseUser), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult GetUserById(
        [FromRoute] int id,
        [FromHeader(Name = "Authorization")] string token,
        [FromQuery] string? search = null
    )
    {
        // id = route parameter (required), search = query parameter (optional)

        Console.WriteLine($"Authorization token: {token}");

        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound("User not found");
        }

        return Ok(user);
    }
}