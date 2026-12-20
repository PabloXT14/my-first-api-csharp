using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MyFirstApiCsharpBaseController : ControllerBase
{
    public string Author { get; set; } = "Pablo Alan";
}