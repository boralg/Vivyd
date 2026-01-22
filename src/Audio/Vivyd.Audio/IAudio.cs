namespace Vivyd.Audio;

/// <summary>
/// Represents an audio asset.
/// </summary>
public interface IAudio : IAssetId<int>, IDisposable
{
    /// <summary>
    /// The length of the audio in seconds.
    /// </summary>
    float Length { get; }

    /// <summary>
    /// Plays the audio.
    /// </summary>
    void Play();
}