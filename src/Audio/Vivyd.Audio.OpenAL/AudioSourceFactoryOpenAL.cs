namespace Vivyd.Audio.Silk;

/// <inheritdoc cref="IAudioSourceFactory" />
public class AudioSourceFactoryOpenAL : IAudioSourceFactory
{
    protected AudioContextOpenAL Context { get; }

    public AudioSourceFactoryOpenAL(AudioContextOpenAL context)
    {
        Context = context;
    }

    public IAudioSource Create(IAudio audio)
    {
        if (audio is not AudioOpenAL audioSilk)
            throw new ArgumentException(
                $"The audio of type '{audio.GetType().Name}' is not assignable to the audio source of type '{GetType().Name}'." +
                $" Expected type is '{nameof(AudioOpenAL)}'.",
                nameof(audioSilk));

        return new AudioSourceOpenAL(Context, audioSilk);
    } 
}