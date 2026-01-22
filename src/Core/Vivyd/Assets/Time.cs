namespace Vivyd;

/// <summary>
/// Represents a time structure with delta time and total elapsed time values.
/// </summary>
public record struct Time(
float DeltaTime,
float TotalElapsed)
{
    /// <summary>
    /// The time in seconds since the last frame.
    /// </summary>
    public float DeltaTime { get; set; } = DeltaTime;

    /// <summary>
    /// The total elapsed time in seconds since the application started.
    /// </summary>
    public float TotalElapsed { get; set; } = TotalElapsed;
}