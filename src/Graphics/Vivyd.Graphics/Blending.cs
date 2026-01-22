namespace Vivyd.Graphics;

/// <summary>
/// Specifies the blend factor to use when blending colors.
/// </summary>
public enum BlendFactor
{
    /// <summary>
    /// The value 0.
    /// </summary>
    Zero,

    /// <summary>
    /// The value 1.
    /// </summary>
    One,

    /// <summary>
    /// The source color.
    /// </summary>
    SourceColor,

    /// <summary>
    /// The inverse of the source color.
    /// </summary>
    InverseSourceColor,

    /// <summary>
    /// The source alpha value.
    /// </summary>
    SourceAlpha,

    /// <summary>
    /// The inverse of the source alpha value.
    /// </summary>
    InverseSourceAlpha,

    /// <summary>
    /// The destination color.
    /// </summary>
    DestinationColor,

    /// <summary>
    /// The inverse of the destination color.
    /// </summary>
    InverseDestinationColor,

    /// <summary>
    /// The destination alpha value.
    /// </summary>
    DestinationAlpha,

    /// <summary>
    /// The inverse of the destination alpha value.
    /// </summary>
    InverseDestinationAlpha,

    /// <summary>
    /// The blend factor specified in the blend state.
    /// </summary>
    Constant,

    /// <summary>
    /// The inverse of the blend factor specified in the blend state.
    /// </summary>
    InverseConstant
}

/// <summary>
/// Specifies the blend operation to use when blending colors.
/// </summary>
public enum BlendOperation
{
    /// <summary>
    /// Add source and destination colors together.
    /// </summary>
    Add,

    /// <summary>
    /// Subtract the source color from the destination color.
    /// </summary>
    Subtract,

    /// <summary>
    /// Subtract the destination color from the source color.
    /// </summary>
    ReverseSubtract,

    /// <summary>
    /// Use the minimum value of the source and destination colors.
    /// </summary>
    Min,

    /// <summary>
    /// Use the maximum value of the source and destination colors.
    /// </summary>
    Max
}

/// <summary>
/// Represents a blending configuration for a graphics pipeline.
/// </summary>
public record Blending
{
    /// <summary>
    /// The source color factor for the blending operation.
    /// </summary>
    public BlendFactor SourceColorFactor { get; init; } = BlendFactor.SourceAlpha;

    /// <summary>
    /// The destination color factor for the blending operation.
    /// </summary>
    public BlendFactor DestinationColorFactor { get; init; } = BlendFactor.InverseSourceAlpha;

    /// <summary>
    /// The color operation for the blending.
    /// </summary>
    public BlendOperation ColorOperation { get; init; } = BlendOperation.Add;

    /// <summary>
    /// The source alpha factor for the blending operation.
    /// </summary>
    public BlendFactor SourceAlphaFactor { get; init; } = BlendFactor.InverseDestinationAlpha;

    /// <summary>
    /// The destination alpha factor for the blending operation.
    /// </summary>
    public BlendFactor DestinationAlphaFactor { get; init; } = BlendFactor.One;

    /// <summary>
    /// The alpha operation for the blending.
    /// </summary>
    public BlendOperation AlphaOperation { get; init; } = BlendOperation.Add;

    /// <summary>
    /// The blend constant color.
    /// </summary>
    public Color? BlendConstant { get; set; }
}