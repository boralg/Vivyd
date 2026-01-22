using Silk.NET.OpenAL;

namespace Vivyd.Audio.Silk;

/// <inheritdoc cref="IAudioSource" />
public class AudioSourceOpenAL : AssetId, IAudioSource
{
    protected AudioContextOpenAL Context { get; }
    protected uint Source { get; }

    public AudioSourceOpenAL(AudioContextOpenAL context, AudioOpenAL audio)
    {
        Context = context;
        Source = context.Al.GenSource();
        context.Al.SetSourceProperty(Source, SourceInteger.Buffer, audio.Buffer);

        Audio = audio;
    }

    public IAudio Audio { get; set; }
    public bool IsPlaying
    {
        get
        {
            Context.Al.GetSourceProperty(Source, GetSourceInteger.SourceState, out int state);
            return state == (int)SourceState.Playing;
        }
        set
        {
            if (value)
            {
                if (IsPlaying) return;
                Play();
            }

            if (!IsPlaying) return;
            Pause();
        }
    }

    public float PlaybackDuration
    {
        get
        {
            Context.Al.GetSourceProperty(Source, SourceFloat.SecOffset, out float offset);
            return offset;
        }
        set => Context.Al.SetSourceProperty(Source, SourceFloat.SecOffset, value);
    }

    public float Volume
    {
        get
        {
            Context.Al.GetSourceProperty(Source, SourceFloat.Gain, out float offset);
            return offset;
        }
        set => Context.Al.SetSourceProperty(Source, SourceFloat.Gain, value);
    }

    public void Play()
    {
        Context.Al.SourcePlay(Source);
    }

    public void Pause()
    {
        Context.Al.SourcePause(Source);
    }

    public void Stop()
    {
        Context.Al.SourceStop(Source);
    }
}