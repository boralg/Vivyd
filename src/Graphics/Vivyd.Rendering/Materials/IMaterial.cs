namespace Vivyd.Rendering;

/// <summary>
/// Represents a generic material that can be applied during rendering to alter the visual effects.
/// </summary>
public interface IMaterial : IAssetId<int>
{
    /// <summary>
    /// Applies the relevant settings to use the material in rendering.
    /// </summary>
    void Bind();
}