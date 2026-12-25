using Microsoft.AspNetCore.Mvc;
using MyFirstApiCsharp.Api.Communication.Requests;
using MyFirstApiCsharp.Api.Communication.Responses;
using MyFirstApiCsharp.Api.Entities;

namespace MyFirstApiCsharp.Api.Controllers;

public class UserController : MyFirstApiCsharpBaseController
{
    private static readonly List<User> Users = [];


    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseUser>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public IActionResult GetUsers()
    {
        var customKey = GetCustomKey();

        return Ok(new
        {
            Message = "Users retrieved successfully",
            Key = customKey,
            Users = Users.Select(u => new ResponseUser
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email
            }).ToList()
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseUser), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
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
            return NotFound(new ResponseErrorJson { Errors = ["User not found"] });
        }

        return Ok(user);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterUser), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public IActionResult CreateUser([FromBody] RequestRegisterUserJson requestUser)
    {
        var validationErrors = new List<string>();

        if (string.IsNullOrWhiteSpace(requestUser.Name)
            || string.IsNullOrWhiteSpace(requestUser.Email)
            || string.IsNullOrWhiteSpace(requestUser.Password)
        )
        {
            validationErrors.Add("Name, Email, and Password are required fields.");
        }

        if (Users.Any(u => u.Email == requestUser.Email))
        {
            validationErrors.Add("Email already exists.");
        }

        if (requestUser.Password.Length < 6)
        {
            validationErrors.Add("Password must be at least 6 characters long.");
        }

        if (validationErrors.Any())
        {
            return BadRequest(new ResponseErrorJson { Errors = validationErrors });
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
            return NotFound(new ResponseErrorJson { Errors = ["User not found"] });
        }

        var name = !string.IsNullOrWhiteSpace(requestUser.Name) ? requestUser.Name : user.Name;
        var email = !string.IsNullOrWhiteSpace(requestUser.Email) ? requestUser.Email : user.Email;

        user.Name = name;
        user.Email = email;

        return NoContent();
    }

    [HttpPut("{id}/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult UpdateUserPassword(
        [FromRoute] int id,
        [FromBody] RequestUpdateUserPasswordJson requestUser
    )
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound(new ResponseErrorJson { Errors = ["User not found"] });
        }

        if (user.Password != requestUser.CurrentPassword)
        {
            return BadRequest(new ResponseErrorJson { Errors = ["Current password is incorrect"] });
        }

        if (requestUser.NewPassword.Length < 6)
        {
            return BadRequest(new ResponseErrorJson { Errors = ["New password must be at least 6 characters long"] });
        }

        user.Password = requestUser.NewPassword;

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
            return NotFound(new ResponseErrorJson { Errors = ["User not found"] });
        }

        Users.Remove(user);

        return NoContent();
    }
}