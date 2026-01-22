using System.Runtime.InteropServices;

namespace Vivyd.Rendering.SpriteRendering.QuadInfo;

[StructLayout(LayoutKind.Sequential)]
public struct QuadBuilderInfo
{
    public Matrix4 wvp;
    public float textureWidth, textureHeight;
    public float pixelsPerUnit;
    public int vertexStart;
}