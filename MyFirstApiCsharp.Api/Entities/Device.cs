namespace MyFirstApiCsharp.Api.Entities;

public abstract class Device
{
    public abstract string Name { get; }

    protected bool IsConnected() => false;

    public abstract string GetBrand();

    public virtual string Greeting()
    {
        return "Hello!";
    }
}