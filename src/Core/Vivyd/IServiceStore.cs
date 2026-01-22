namespace Vivyd;

/// <summary>
/// Represents a container for application services.
/// </summary>
public interface IServiceStore
{
    /// <summary>
    /// Adds a service to the store and returns the modified service store.
    /// </summary>
    /// <typeparam name="T">The type of the service being added.</typeparam>
    /// <param name="service">The service instance to add.</param>
    /// <returns>The modified IServiceStore instance.</returns>
    IServiceStore Add<T>(T service);

    /// <summary>
    /// Sets a service in the store.
    /// </summary>
    /// <typeparam name="T">The type of the service being set.</typeparam>
    /// <param name="service">The service instance to set.</param>
    void Set<T>(T service);

    /// <summary>
    /// Gets a service from the store.
    /// </summary>
    /// <typeparam name="T">The type of the service being retrieved.</typeparam>
    /// <returns>The service instance of type T.</returns>
    T Get<T>();

    /// <summary>
    /// Checks whether a service exists in the store.
    /// </summary>
    /// <typeparam name="T">The type of the service being checked.</typeparam>
    /// <returns>true if a service of type T exists in the store; otherwise, false.</returns>
    bool Has<T>();
}