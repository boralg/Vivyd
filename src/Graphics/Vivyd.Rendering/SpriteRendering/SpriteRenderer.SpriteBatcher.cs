using Vivyd.Assets;
using Vivyd.Graphics;
using Vivyd.Rendering.SpriteRendering.QuadInfo;

namespace Vivyd.Rendering.SpriteRendering;

public partial class SpriteRenderer
{
    protected class SpriteBatcher
    {
        readonly IGraphics graphics;

        const int MAX_QUADS = 1 << 16;

        readonly Dictionary<QuadBatchId, Bag<QuadDescription>> batches;
        int quadCount;

        GraphicsPipeline currentPipeline;

        readonly MappedPipelineCache rendererPipelineMappings;
        readonly Dictionary<(ISpriteMaterial material, GraphicsPipeline pipeline), GraphicsPipeline>
            materialPipelineMappings;

        QuadBuilderInfo quadBuilderInfo;

        readonly IShaderStorageBuffer<QuadDescription> quadBuffer;

        public SpriteBatcher(IGraphics graphics, GraphicsPipeline pipeline,
            IGraphicsBufferFactory graphicsBufferFactory, SpriteMaterial defaultMaterial)
        {
            this.graphics = graphics;

            currentPipeline = pipeline;

            batches = new();
            batchesById = new();

            rendererPipelineMappings = new();
            materialPipelineMappings = new(new SameAssetId<ISpriteMaterial, GraphicsPipeline, int>());

            quadBuilderInfo = new() { wvp = Matrix4.Identity };

            quadBuffer = graphicsBufferFactory.CreateDynamicShaderStorageBuffer<QuadDescription>(MAX_QUADS);
            pipeline.VertexShader.SetStorageBuffer(quadBuffer, 0);
        }

        protected GraphicsPipeline GetMaterialPipeline(ISpriteMaterial spriteMaterial)
        {
            if (materialPipelineMappings.TryGetValue((spriteMaterial, currentPipeline), out var pipeline))
                return pipeline;

            pipeline = currentPipeline with { FragmentShader = spriteMaterial.FragmentShader };
            materialPipelineMappings.Add((spriteMaterial, currentPipeline), pipeline);

            return pipeline;
        }

        public void SetPipelineState(RendererPipeline pipeline)
        {
            currentPipeline = rendererPipelineMappings.Get(pipeline, currentPipeline);
        }

        public void SetTransform(in Matrix4 transform)
        {
            quadBuilderInfo.wvp = transform;
        }

        IRenderTarget? currentRenderTarget;
        public void SetRenderTarget(IRenderTarget renderTarget)
        {
            currentRenderTarget = renderTarget;
        }

        public void Add(QuadBatchId batchId, in QuadDescription quadDescription)
        {
            if (!batches.TryGetValue(batchId, out var quads))
            {
                quads = new();
                batches.Add(batchId, quads);
            }

            quads.Add(quadDescription);
            if (++quadCount == MAX_QUADS) Draw();
        }

        Bag<(QuadBatchId batchId, Bag<QuadDescription>)> batchesById;

        public void Draw()
        {
            batchesById.Clear();
            foreach (var (id, batch) in batches)
                if (batch.Count != 0)
                    batchesById.Add((id, batch));

            quadBuffer.Fill(FillBuffer);
            int vertexIndex = 0;

            if (currentRenderTarget is not null)
                graphics.SetRenderTarget(currentRenderTarget);

            foreach (var (id, batch) in batchesById)
            {
                graphics.SetPipeline(GetMaterialPipeline(id.material));

                id.material.BindTexture(id.texture.Texture);
                id.material.Bind();

                quadBuilderInfo.textureWidth = id.texture.Width;
                quadBuilderInfo.textureHeight = id.texture.Height;
                quadBuilderInfo.pixelsPerUnit = id.texture.PixelsPerUnit;
                quadBuilderInfo.vertexStart = vertexIndex;
                currentPipeline.VertexShader.SetParameters(quadBuilderInfo);

                graphics.Draw(vertexIndex, batch.Count * 6);
                vertexIndex += batch.Count * 6;

                batch.Clear();
            }

            quadCount = 0;

            return;

            void FillBuffer(Span<QuadDescription> buffer)
            {
                foreach (var (_, batch) in batchesById)
                {
                    ((ReadOnlySpan<QuadDescription>)batch).CopyTo(buffer);
                    buffer = buffer.Slice(batch.Count);
                }
            }
        }
    }
}