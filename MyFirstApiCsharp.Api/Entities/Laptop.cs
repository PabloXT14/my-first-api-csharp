namespace MyFirstApiCsharp.Api.Entities;

public class Laptop : Device
{
    public override string Name => "Laptop";

    public override string GetBrand()
    {
        return "Apple";
    }

    public string GetModel()
    {
        var isConnected = IsConnected();
        if (isConnected)
            return "MacBook";

        return "Unknown";
    }

    public override string Greeting()
    {
        return base.Greeting() + " from Laptop!";
    }
}