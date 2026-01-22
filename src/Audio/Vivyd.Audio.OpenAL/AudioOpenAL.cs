using Silk.NET.OpenAL;

namespace Vivyd.Audio.Silk;

/// <inheritdoc cref="IAudio" />
public class AudioOpenAL : AssetId, IAudio
{
    protected AudioContextOpenAL Context { get; }
    
    /// <summary>
    /// The slot of the audio buffer.
    /// </summary>
    public uint Buffer { get; }

    public float Length { get; }

    public AudioOpenAL(AudioContextOpenAL context, uint buffer)
    {
        Context = context;

        Buffer = buffer;

        Context.Al.GetBufferProperty(buffer, GetBufferInteger.Size, out int bufferSize);
        Context.Al.GetBufferProperty(buffer, GetBufferInteger.Frequency, out int frequency);
        Context.Al.GetBufferProperty(buffer, GetBufferInteger.Channels, out int channels);
        Context.Al.GetBufferProperty(buffer, GetBufferInteger.Bits, out int bitsPerSample);

        Length = (float)bufferSize / (frequency * channels * (bitsPerSample / 8));
    }

    public void Play()
    {
        Context.Manager.Play(this);
    }

    public void Dispose()
    {
        Context.Al.DeleteBuffer(Buffer);
    }
}