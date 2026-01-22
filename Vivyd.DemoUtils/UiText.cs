using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.Rendering;
using Vivyd.TextRendering;

namespace Vivyd.DemoUtils;

public record UiText : Component;

public abstract class UiTextSpawnerSystem : EntitySystem
{
    public Entity AddUiText(Entity entity, string text, float height, Vector2 offset, SpriteMaterial? material = null)
    {
        var font = Services.Get<IAssetBundle>().Get<IFont>("kongtext/kongtext")!.OfSize(8);
        var size = font.Measure(text);

        var scale = height / size.Y;
        size *= scale;

        var pos = offset;
        pos -= size / 2;

        entity
            .Add(new Transform(pos, 0, Vector2.One * scale))
            .Add(new TextComponent(text, font))
            .Add(new SpriteMaterialComponent(material ?? Services.Get<SpriteMaterials>().Default with { TextureSampler = new() }))
            .Add(new LayerComponent(Services.Get<ILayerStack>().Get("ui")))
            .Add(new UiText());

        return entity;
    }
}

public class UiClearSystem : EntitySystem
{
    With<UiText> uiText = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(uiText))
        {
            e.Destroy();
        }
    }
}