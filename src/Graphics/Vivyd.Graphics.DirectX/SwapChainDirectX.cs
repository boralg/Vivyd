using SharpDX.Direct3D11;
using SharpDX.DXGI;
using Vivyd.Graphics.DirectX.Textures;
using Vivyd.Graphics.SwapChains;
using Device = SharpDX.Direct3D11.Device;

namespace Vivyd.Graphics.DirectX;

public class SwapChainDirectX : ISwapChain, IDisposable
{
    Device device;

    public bool IsFullscreen
    {
        get => SwapChain.IsFullScreen;
        set => SwapChain.IsFullScreen = value;
    }


    public SwapChain SwapChain { get; }

    public RenderTargetDirectX? RenderTarget { get; private set; }
    public IRenderTarget BackBuffer => RenderTarget!;

    public SwapChainDirectX(Device device, nint windowHandle, int width, int height)
    {
        this.device = device;
        GetRefreshRate();

        ModeDescription backBufferDesc = new(width, height, new Rational(240, 1), Format.B8G8R8A8_UNorm);
        SwapChainDescription swapChainDesc = new SwapChainDescription
        {
            ModeDescription = backBufferDesc,
            SampleDescription = new SampleDescription(1, 0),
            Usage = Usage.RenderTargetOutput,
            BufferCount = 2,
            OutputHandle = windowHandle,
            IsWindowed = true,
            SwapEffect = SwapEffect.FlipDiscard
        };

        using (Factory factory1 = new Factory1())
            SwapChain = new SwapChain(factory1, device, swapChainDesc);

        UpdateResolution();
    }

    Rational GetRefreshRate()
    {
        Factory1 factory = new Factory1();

        foreach (var adapter in factory.Adapters)
        foreach (var output in adapter.Outputs)
        {
            var displayModes = output.GetDisplayModeList(Format.B8G8R8A8_UNorm,
                DisplayModeEnumerationFlags.Interlaced | DisplayModeEnumerationFlags.Scaling
            );

            foreach (var displayMode in displayModes)
            {
                if (displayMode.Scaling == DisplayModeScaling.Unspecified)
                {
                    int displayWidth = displayMode.Width;
                    int displayHeight = displayMode.Height;
                    Rational displayRefresh = displayMode.RefreshRate;
                }
            }
        }

        return new();
    }

    public void SwapBuffers()
    {
        SwapChain.Present(1, PresentFlags.None);
    }

    public void Resize(int width, int height)
    {
        RenderTarget?.Dispose();
        SwapChain.ResizeBuffers(2, width, height, Format.R8G8B8A8_UNorm, SwapChainFlags.AllowModeSwitch);
        UpdateResolution();

        //Log.Debug($"Resized back buffer to {(width, height)} stored as {(SwapChain.Description.ModeDescription.Width, SwapChain.Description.ModeDescription.Height)}.");
    }

    void UpdateResolution()
    {
        using Texture2D backBufferTexture = SwapChain.GetBackBuffer<Texture2D>(0);
        RenderTarget = new(device, backBufferTexture);
    }

    public void Dispose()
    {
        SwapChain.Dispose();
        RenderTarget?.Dispose();
    }
}