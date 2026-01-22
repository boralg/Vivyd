using Silk.NET.OpenAL;

namespace Vivyd.Audio.Silk;

/// <summary>
/// Represents an OpenAL audio context, responsible for managing audio devices and resources.
/// </summary>
public unsafe class AudioContextOpenAL : IDisposable
{
    public AL Al { get; }
    ALContext alContext;

    Context* context;
    Device* device;

    public AudioManagerOpenAL Manager { get; }

    public AudioContextOpenAL()
    {
        Al = AL.GetApi(true);
        alContext = ALContext.GetApi(true);
        device = alContext.OpenDevice("");

        if (device is null)
            throw new InvalidOperationException("Could not create audio device.");

        context = alContext.CreateContext(device, null);
        alContext.MakeContextCurrent(context);

        Manager = new(new(this));
    }

    public void Dispose()
    {
        alContext.DestroyContext(context);
        alContext.CloseDevice(device);
        Al.Dispose();
        alContext.Dispose();
    }
}