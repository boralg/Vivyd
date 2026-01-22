using System.Runtime.InteropServices;
using Vivyd.Graphics;

namespace Vivyd.Rendering.SpriteRendering.QuadInfo;

[StructLayout(LayoutKind.Sequential)]
public readonly struct QuadDescription
{
    public readonly Vector2 position;
    public readonly Vector2 pivot;
    public readonly Vector2 scale;
    public readonly Vector2 topLeftUv;
    public readonly float uvWidth, uvHeight;
    public readonly float rotation;
    readonly float relativeScale;


    public QuadDescription(Vector2 position, ITexture texture)
    {
        this.position = position;

        uvWidth = texture.Width;
        uvHeight = texture.Height;

        scale = Vector2.One;
        relativeScale = 1.0f;
    }

    public QuadDescription(RectangleF targetArea)
    {
        position = targetArea.Location;

        uvWidth = targetArea.Width;
        uvHeight = targetArea.Height;

        scale = new(targetArea.Width, targetArea.Height);
        //relativeScale = 0.0f;
    }

    public QuadDescription(SpriteTransform renderTransform, ITexture texture)
    {
        position = renderTransform.Position;
        pivot = renderTransform.Pivot;
        scale = renderTransform.Scale;
        rotation = renderTransform.Rotation;

        uvWidth = texture.Width;
        uvHeight = texture.Height;

        relativeScale = 1.0f;
    }

    public QuadDescription(SpriteArea renderArea, ITexture texture)
    {
        position = renderArea.Target.Location;
        pivot = renderArea.RotationPivot;
        scale = new(renderArea.Target.Width, renderArea.Target.Height);
        rotation = renderArea.Rotation;

        uvWidth = texture.Width;
        uvHeight = texture.Height;

        relativeScale = 0.0f;
    }

    public QuadDescription(SpriteTransform renderTransform, RectangleF sourceArea)
    {
        position = renderTransform.Position;
        pivot = renderTransform.Pivot;
        scale = renderTransform.Scale;
        rotation = renderTransform.Rotation;

        topLeftUv = sourceArea.TopLeft;
        uvWidth = sourceArea.Width;
        uvHeight = sourceArea.Height;

        relativeScale = 1.0f;
    }

    public QuadDescription(SpriteArea renderArea, RectangleF sourceArea)
    {
        position = renderArea.Target.Location;
        pivot = renderArea.RotationPivot;
        scale = new(renderArea.Target.Width, renderArea.Target.Height);
        rotation = renderArea.Rotation;

        topLeftUv = sourceArea.TopLeft;
        uvWidth = sourceArea.Width;
        uvHeight = sourceArea.Height;

        //relativeScale = 0.0f;
    }
}