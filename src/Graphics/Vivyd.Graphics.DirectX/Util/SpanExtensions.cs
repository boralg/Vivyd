namespace Vivyd.Graphics.DirectX.Util;

public static class SpanExtensions
{
    public static unsafe nint ToPtr<T>(this ReadOnlySpan<T> span) where T : unmanaged
    {
        fixed (T* first = &span[0])
            return (nint)first;
    }
}