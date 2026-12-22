namespace MyFirstApiCsharp.Api.Entities;

public class Smartphone : Device
{
    public override string Name => "Smartphone";

    public override string GetBrand()
    {
        return "Samsung";
    }
}