using Microsoft.AspNetCore.Mvc;
using MyFirstApiCsharp.Api.Communication.Requests;
using MyFirstApiCsharp.Api.Communication.Responses;
using MyFirstApiCsharp.Api.Entities;

namespace MyFirstApiCsharp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static readonly List<User> Users = [];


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

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterUser), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult CreateUser([FromBody] RequestRegisterUserJson requestUser)
    {
        if (string.IsNullOrWhiteSpace(requestUser.Name) || string.IsNullOrWhiteSpace(requestUser.Email))
        {
            return BadRequest("Name and Email are required");
        }

        var newUser = new User
        {
            Id = Users.Count + 1,
            Name = requestUser.Name,
            Email = requestUser.Email,
            Password = requestUser.Password
        };

        Users.Add(newUser);

        return Created(string.Empty, new ResponseRegisterUser
        {
            Id = newUser.Id,
            Name = newUser.Name
        });
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult UpdateUser([FromRoute] int id, [FromBody] RequestUpdateUserProfileJson requestUser)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound(new ResponseErrorJson { Error = "User not found" });
        }

        var name = !string.IsNullOrWhiteSpace(requestUser.Name) ? requestUser.Name : user.Name;
        var email = !string.IsNullOrWhiteSpace(requestUser.Email) ? requestUser.Email : user.Email;

        user.Name = name;
        user.Email = email;

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound(new ResponseErrorJson { Error = "User not found" });
        }

        Users.Remove(user);

        return NoContent();
    }
}