using Vivyd.Rendering.MeshRendering;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.TextRendering;

namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents an abstract base record for drawable components.
/// </summary>
public abstract record DrawableComponent : Component;

/// <summary>
/// Represents a drawable sprite component.
/// </summary>
public record Sprite(ISpriteTexture Texture) : DrawableComponent
{
    /// <summary>
    /// The sprite texture of the entity.
    /// </summary>
    public ISpriteTexture Texture = Texture;
}

/// <summary>
/// Represents a drawable text component.
/// </summary>
public record TextComponent(string Text, ISizedFont Font) : DrawableComponent
{
    /// <summary>
    /// The text content of the entity.
    /// </summary>
    public string Text = Text;

    /// <summary>
    /// The sized font of the entity.
    /// </summary>
    public ISizedFont Font = Font;

    /// <summary>
    /// Constructs a new TextComponent with the given text, font, and font size.
    /// </summary>
    /// <param name="Text">The text content.</param>
    /// <param name="Font">The font.</param>
    /// <param name="Size">The font size.</param>
    public TextComponent(string Text, IFont Font, int Size) : this(Text, Font.OfSize(Size))
    { }
}

/// <summary>
/// Represents a drawable mesh component.
/// </summary>
public record MeshComponent(IMesh Mesh) : DrawableComponent
{
    /// <summary>
    /// The mesh of the entity.
    /// </summary>
    public IMesh Mesh = Mesh;
}
