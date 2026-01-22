using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Vivyd;

internal static class MemUtil
{
    public static Span<TOut> AsSpan<TIn, TOut>(ref TIn value) where TIn : unmanaged where TOut : struct
    {
        Span<TIn> valSpan = MemoryMarshal.CreateSpan(ref value, 1);
        return MemoryMarshal.Cast<TIn, TOut>(valSpan);
    }

    public static Span<float> AsFloatSpan<T>(ref T value) where T : unmanaged => AsSpan<T, float>(ref value);

    public static ReadOnlySpan<TOut> AsReadOnlySpan<TIn, TOut>(in TIn value) where TIn : unmanaged where TOut : struct
    {
        ReadOnlySpan<TIn> valSpan = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in value), 1);
        return MemoryMarshal.Cast<TIn, TOut>(valSpan);
    }

    public static ReadOnlySpan<float> AsFloatReadOnlySpan<T>(in T value) where T : unmanaged => AsReadOnlySpan<T, float>(in value);
}