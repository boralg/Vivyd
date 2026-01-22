using Vivyd.Services;

namespace Vivyd.App;

/// <inheritdoc />
public class App : IApp
{
    ServiceStore services;
    public IServiceStore Services => services;

    public App()
    {
        services = new();
        services.Add<IApp>(this);
    }

    public event Action? Closing;
    bool isClosing;
    public void Close()
    {
        if (isClosing) return;

        isClosing = true;
        Closing?.Invoke();
    }
}