using Vivyd.Graphics;

namespace Vivyd.Rendering.MeshRendering;

public class Mesh<T> : IMesh<T> where T : unmanaged
{
    T[] vertices;
    ushort[]? indices;

    IVertexBuffer<T> vertexBuffer;
    IIndexBuffer<ushort>? indexBuffer;

    public Span<T> Vertices
    {
        get => vertices;
        set
        {
            if (vertices != value)
                value.CopyTo(vertices);

            vertexBuffer.Fill(value);
        }
    }

    public bool IsIndexed => indices is not null;

    public Span<ushort> Indices
    {
        get
        {
            if (!IsIndexed)
                throw new InvalidOperationException("The mesh is not indexed.");

            return indices;
        }
        set
        {
            if (!IsIndexed)
                throw new InvalidOperationException("The mesh is not indexed.");

            if (indices != value)
                value.CopyTo(indices);

            indexBuffer!.Fill(value);
        }
    }

    public Mesh(Span<T> vertices, IGraphicsBufferFactory graphicsBufferFactory)
    {
        this.vertices = vertices.ToArray();
        vertexBuffer = graphicsBufferFactory.CreateDynamicVertexBuffer<T>(vertices);
    }

    public Mesh(Span<T> vertices, Span<ushort> indices, IGraphicsBufferFactory graphicsBufferFactory)
    {
        this.vertices = vertices.ToArray();
        this.indices = indices.ToArray();

        vertexBuffer = graphicsBufferFactory.CreateDynamicVertexBuffer<T>(vertices);
        indexBuffer = graphicsBufferFactory.CreateDynamicIndexBuffer(indices);
    }

    public GraphicsPipeline Bind(GraphicsPipeline graphicsPipeline) => IsIndexed
        ? graphicsPipeline with { VertexBuffer = vertexBuffer }
        : graphicsPipeline with { VertexBuffer = vertexBuffer, IndexBuffer = indexBuffer };

    public int Id { get; } = IAssetId.GetInt();
}