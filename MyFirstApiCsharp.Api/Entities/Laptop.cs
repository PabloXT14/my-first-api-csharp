namespace MyFirstApiCsharp.Api.Entities;

// sealed: A sealed class cannot be inherited. This means that no other class can derive from a sealed class. In this case, the Laptop class is sealed, so it cannot be used as a base class for any other class.
public sealed class Laptop : Device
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