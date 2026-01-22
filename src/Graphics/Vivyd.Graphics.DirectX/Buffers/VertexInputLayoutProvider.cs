using SharpDX.Direct3D11;
using SharpDX.DXGI;
using System.Runtime.InteropServices;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <summary>
/// Provides functionality for creating vertex input layouts based on given types.
/// </summary>
public static class VertexInputLayoutProvider
{
    static Dictionary<Type, InputElement[]> cache = new();

    /// <summary>
    /// Returns an array of <see cref="InputElement"/>s that describe the input layout for the specified type.
    /// </summary>
    /// <param name="type">The type for which to generate the input layout.</param>
    /// <returns>An array of <see cref="InputElement"/>s describing the input layout for the given type.</returns>
    public static InputElement[] OfType(Type type)
    {
        if (cache.TryGetValue(type, out var elements))
            return elements;

        elements = OfTypeInternal(type);
        cache.Add(type, elements);

        return elements;
    }

    static InputElement[] OfTypeInternal(Type type)
    {
        if (ToBaseType(type, out var baseRepr))
            return new[] { baseRepr };

        int offset = 0;

        List<InputElement> inputElements = new();
        foreach (var field in type.GetFields())
        {
            //TODO: use attribute instead
            if (!field.Name.StartsWith("padding"))
            {
                if (!ToBaseType(field.FieldType, out var baseElement))
                    throw new ArgumentException("Unknown type for vertices.", field.FieldType.ToString());

                baseElement.SemanticName = field.Name.ToUpper();
                baseElement.AlignedByteOffset = offset;

                inputElements.Add(baseElement);
            }

            offset += Marshal.SizeOf(field.FieldType);
        }

        return inputElements.ToArray();
    }

    static bool ToBaseType(Type type, out InputElement element)
    {
        if (type == typeof(Vector3)) element = new("POSITION", 0, Format.R32G32B32_Float, 0, 0);
        else if (type == typeof(Color)) element = new("COLOR", 0, Format.R8G8B8A8_UNorm, 0, 0);
        else if (type == typeof(Vector2)) element = new("TEXCOORD", 0, Format.R32G32_Float, 0, 0);
        else if (type == typeof(System.Numerics.Vector2)) element = new("TEXCOORD", 0, Format.R32G32_Float, 0, 0);
        else if (type == typeof(float)) element = new("PADDING", 0, Format.R32_Float, 0, 0);
        else
        {
            element = default;
            return false;
        }

        return true;
    }
}