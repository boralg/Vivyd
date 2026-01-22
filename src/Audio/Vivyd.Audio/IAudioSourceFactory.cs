namespace Vivyd.Audio;

/// <summary>
/// Provides a factory for creating <see cref="IAudioSource"/>s.
/// </summary>
public interface IAudioSourceFactory
{
    /// <summary>
    /// Creates an <see cref="IAudioSource"/> from the provided <see cref="IAudio"/>
    /// </summary>
    /// <param name="audio">The <see cref="IAudio"/> to create a source of.</param>
    /// <returns></returns>
    IAudioSource Create(IAudio audio);
}