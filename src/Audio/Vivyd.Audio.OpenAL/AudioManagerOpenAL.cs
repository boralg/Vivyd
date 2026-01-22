using Vivyd.Assets;

namespace Vivyd.Audio.Silk;

/// <summary>
/// Manages OpenAL audio resources and playback.
/// </summary>
public class AudioManagerOpenAL
{
    AudioSourceFactoryOpenAL audioSourceFactory;
    Dictionary<AudioOpenAL, AudioSourceOpenAL> sourceCache;

    public AudioManagerOpenAL(AudioSourceFactoryOpenAL audioSourceFactory)
    {
        this.audioSourceFactory = audioSourceFactory;
        sourceCache = new(new SameAssetId<AudioOpenAL, int>());
    }

    /// <summary>
    /// Plays the specified audio.
    /// </summary>
    /// <param name="audio">The audio to play.</param>
    public void Play(AudioOpenAL audio)
    {
        if (!sourceCache.TryGetValue(audio, out var source))
        {
            source = (AudioSourceOpenAL)audioSourceFactory.Create(audio);
            sourceCache.Add(audio, source);
        }

        source.Stop();
        source.Play();
    }
}