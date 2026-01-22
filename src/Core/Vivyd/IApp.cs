namespace Vivyd;

/// <summary>
/// Represents an application with a set of services.
/// </summary>
public interface IApp
{
    /// <summary>
    /// The service store that provides access to the application's services.
    /// </summary>
    IServiceStore Services { get; }

    /// <summary>
    /// Occurs when the application is closing.
    /// </summary>
    event Action Closing;

    /// <summary>
    /// Close the application.
    /// </summary>
    void Close();
}