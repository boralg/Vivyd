using Vivyd.Assets.AssetLoaders;

namespace Vivyd.TextRendering.Assets.AssetLoaders;

/// <summary>
/// Represents a loader that loads fonts from files.
/// </summary>
public class FontFileLoader : AssetFileLoader<IFont>
{
    public override IFont Load(string path) => new Font(File.ReadAllBytes(path));
}