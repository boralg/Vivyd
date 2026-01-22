using Vivyd.Assets;
using Vivyd.Graphics;

namespace Vivyd.Rendering.MeshRendering;

public class MeshRenderer : Renderer<IMeshRenderer>, IMeshRenderer
{
    IGraphics graphics;

    GraphicsPipeline graphicsPipeline;
    readonly MappedPipelineCache rendererPipelineMappings;
    readonly Dictionary<(IMeshMaterial material, GraphicsPipeline pipeline), GraphicsPipeline> materialPipelineMappings; 
    readonly Dictionary<(IMesh mesh, GraphicsPipeline pipeline), GraphicsPipeline> meshPipelineMappings; 

    public MeshRenderer(RendererPipeline pipeline, IGraphics graphics) : base(pipeline)
    {
        this.graphics = graphics;

        graphicsPipeline = new(
            PrimitiveType.TriangleList,
            null,
            null,
            null!,
            pipeline.Rasterizer!,
            null!,
            pipeline.Blending
        );

        rendererPipelineMappings = new();
        materialPipelineMappings = new(new SameAssetId<IMeshMaterial, GraphicsPipeline, int>());
        meshPipelineMappings = new(new SameAssetId<IMesh, GraphicsPipeline, int>());
    }

    // TODO: refactor
    GraphicsPipeline GetMaterialPipeline(IMeshMaterial meshMaterial)
    {
        if (materialPipelineMappings.TryGetValue((meshMaterial, graphicsPipeline), out var newPipeline))
            return newPipeline;

        newPipeline = graphicsPipeline with
        {
            VertexShader = meshMaterial.VertexShader,
            FragmentShader = meshMaterial.FragmentShader
        };

        materialPipelineMappings.Add((meshMaterial, graphicsPipeline), newPipeline);

        return newPipeline;
    }

    GraphicsPipeline GetMeshPipeline(IMesh mesh, GraphicsPipeline pipeline)
    {
        if (meshPipelineMappings.TryGetValue((mesh, pipeline), out var newPipeline))
            return newPipeline;

        newPipeline = mesh.Bind(pipeline);

        meshPipelineMappings.Add((mesh, pipeline), newPipeline);

        return newPipeline;
    }

    protected override void SetTransform(in Matrix4 transform) { }
    protected override void SetRenderTarget(IRenderTarget renderTarget)
    {
        graphics.SetRenderTarget(renderTarget);
    }
    protected override void SetPipelineState(RendererPipeline pipeline)
    {
        graphicsPipeline = rendererPipelineMappings.Get(pipeline, graphicsPipeline);
    }

    public override void Display()
    { }

    public override void Pass(Action<IMeshRenderer> drawAction)
    {
        drawAction(this);
    }

    public void Draw<T>(IMesh<T> mesh, IMeshMaterial<T> material) where T : unmanaged
    {
        graphics.SetPipeline(GetMeshPipeline(mesh, GetMaterialPipeline(material)));
        
        material.Bind();
        material.BindTransform(pipeline.Transform);

        if (mesh.IsIndexed) graphics.DrawIndexed();
        graphics.Draw();
    }

    public void Draw<T>(IMesh<T> mesh, MeshTransform transform, IMeshMaterial<T> material) where T : unmanaged =>
        Draw(mesh,
            Matrix4.Translation(transform.Pivot + transform.Position)
            * Matrix4.Scaling(new Vector3(transform.Scale, 1))
            * Matrix4.RotationZ(transform.Rotation)
            * Matrix4.Translation(-transform.Pivot),
            material);

    public void Draw<T>(IMesh<T> mesh, Matrix4 transform, IMeshMaterial<T> material) where T : unmanaged
    {
        graphics.SetPipeline(GetMeshPipeline(mesh, GetMaterialPipeline(material)));

        material.Bind();
        material.BindTransform(pipeline.Transform * transform);

        if (mesh.IsIndexed) graphics.DrawIndexed();
        graphics.Draw();
    }
}