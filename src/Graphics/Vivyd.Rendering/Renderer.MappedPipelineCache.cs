using Vivyd.Assets;
using Vivyd.Graphics;

namespace Vivyd.Rendering;

public abstract partial class Renderer<TSelf>
{
    protected class MappedPipelineCache
    {
        readonly Dictionary<RendererPipeline, GraphicsPipeline> cache;

        public MappedPipelineCache()
        {
            cache = new(new SameAssetId<RendererPipeline, int>());
        }

        public GraphicsPipeline Get(RendererPipeline pipelineState, GraphicsPipeline graphicsPipeline)
        {
            if (cache.TryGetValue(pipelineState, out var newGraphicsPipeline))
                return newGraphicsPipeline;

            newGraphicsPipeline = graphicsPipeline with
            {
                Rasterizer = pipelineState.Rasterizer,
                Blending = pipelineState.Blending
            };

            cache.Add(pipelineState, newGraphicsPipeline);
            return newGraphicsPipeline;
        }
    }
}