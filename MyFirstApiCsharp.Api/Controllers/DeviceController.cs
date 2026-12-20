using Microsoft.AspNetCore.Mvc;

namespace MyFirstApiCsharp.Api.Controllers;

public class DeviceController : MyFirstApiCsharpBaseController
{
    [HttpGet]
    public IActionResult GetDevices()
    {
        return Ok(new List<string> { "Device1", "Device2", "Device3" });
    }
}