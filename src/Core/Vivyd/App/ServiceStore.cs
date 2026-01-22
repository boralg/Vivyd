using System.ComponentModel.Design;

namespace Vivyd.Services;

/// <inheritdoc cref="IServiceStore"/>
public class ServiceStore : IServiceStore
{
    readonly ServiceContainer serviceContainer;

    public ServiceStore()
    {
        serviceContainer = new();
    }

    public IServiceStore Add<T>(T service)
    {
        serviceContainer.AddService(typeof(T), service!);
        return this;
    }

    public void Set<T>(T service)
    {
        serviceContainer.RemoveService(typeof(T));
        serviceContainer.AddService(typeof(T), service!);
    }

    public T Get<T>()
    {
        var service = serviceContainer.GetService(typeof(T));
        if (service is null) throw new InvalidOperationException($"The service of type {typeof(T).Name} is not found.");

        return (T)service;
    }

    public bool Has<T>() => serviceContainer.GetService(typeof(T)) is not null;
}