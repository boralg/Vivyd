namespace Vivyd.Audio;

/// <summary>
/// Represents an audio source, which plays back audio.
/// </summary>
public interface IAudioSource : IAssetId<int>
{
    /// <summary>
    /// The <see cref="IAudio"/> this <see cref="IAudioSource"/> is emitting.
    /// </summary>
    IAudio Audio { get; set; }

    /// <summary>
    /// Returns whether this <see cref="IAudioSource"/> is currently playing the <see cref="IAudio"/> bound to it.
    /// </summary>
    bool IsPlaying { get; set; }

    /// <summary>
    /// The current progress of the playback <see cref="IAudio"/> in seconds.
    /// </summary>
    float PlaybackDuration { get; set; }

    /// <summary>
    /// The volume of this <see cref="IAudioSource"/> on 2-logarithmic scale.
    /// A value of 1 represents no amplification.
    /// A value of 0 represents no sound.
    /// </summary>
    float Volume { get; set; }

    /// <summary>
    /// Play the bound <see cref="IAudio"/>.
    /// </summary>
    void Play();

    /// <summary>
    /// Pause the bound <see cref="IAudio"/>.
    /// </summary>
    void Pause();

    /// <summary>
    /// Stop the bound <see cref="IAudio"/>, resetting the PlaybackTime to zero (the beginning of the audio clip).
    /// </summary>
    void Stop();
}