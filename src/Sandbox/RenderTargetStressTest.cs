using Vivyd.Graphics.DirectX;
using Vivyd.Graphics.DirectX.Textures;

namespace Sandbox;

public static class RenderTargetStressTest
{
    public static void Run(GraphicsDirectX graphics)
    {
        Console.WriteLine("[RenderTargetStressTest] Creating render targets...");

        TextureFactoryDirectX textureFactory = new(graphics.Device);
        List<RenderTargetDirectX> renderTargets = new();

        for (int i = 0; i < 1_000; i++)
            renderTargets.Add((RenderTargetDirectX)textureFactory.CreateRenderTarget(1920, 1080));

        Console.WriteLine("[RenderTargetStressTest] Render target creation done.");

        foreach (var renderTarget in renderTargets)
            renderTarget.Dispose();

        Console.WriteLine("[RenderTargetStressTest] Freed all allocated render targets successfully.");
    }
}