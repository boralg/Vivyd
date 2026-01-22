using Vivyd.Graphics.SwapChains;

namespace Vivyd.Graphics.DirectX;

public partial class GraphicsDirectX : ISwapChainSource
{
    public ISwapChain CreateSwapChain(nint windowHandle, int width, int height) =>
        new SwapChainDirectX(Device, windowHandle, width, height);
}