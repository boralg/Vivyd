using Vivyd.Graphics;

namespace Vivyd.Rendering.MeshRendering;

public class MeshFactory : IMeshFactory
{
    IGraphicsBufferFactory graphicsBufferFactory;

    public MeshFactory(IGraphicsBufferFactory graphicsBufferFactory)
    {
        this.graphicsBufferFactory = graphicsBufferFactory;
    }

    public IMesh<T> Create<T>(Span<T> vertices) where T : unmanaged => 
        new Mesh<T>(vertices, graphicsBufferFactory);

    public IMesh<T> Create<T>(Span<T> vertices, Span<ushort> indices) where T : unmanaged => 
        new Mesh<T>(vertices, graphicsBufferFactory);
}