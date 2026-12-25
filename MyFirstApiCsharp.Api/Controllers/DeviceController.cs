using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

public class DeviceController : MyFirstApiCsharpBaseController
{
    [HttpGet]
    public IActionResult GetDevice()
    {
        var customKey = GetCustomKey();

        return Ok(new
        {
            Message = "Device retrieved successfully",
            Key = customKey
        });
    }
}