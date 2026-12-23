using Microsoft.AspNetCore.Mvc;
using MyFirstApiCsharp.Api.Entities;

namespace MyFirstApiCsharp.Api.Controllers;

public class DeviceController : MyFirstApiCsharpBaseController
{
    [HttpGet]
    public IActionResult GetDevice()
    {
        // var device = new Device(); // This line will cause a compilation error because Device is an abstract class and cannot be instantiated directly.

        var laptop = new Laptop();

        // var x = laptop.IsConnected(); // This line will cause a compilation error because IsConnected is protected and cannot be accessed from here.

        var model = laptop.GetModel();

        var message = laptop.Greeting(); // This line will call the overridden Greeting method in the Laptop class.

        Console.WriteLine(message); // This will output: "Hello! from Laptop!"

        return Ok(model);
    }
}