using Vivyd;
using Vivyd.DemoUtils;
using Vivyd.ECS.Standard;
using Vivyd.Rendering;


public class TitleTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Snake", 0.1f, Vector2.UnitY * 0.6f)
            .Add(new SpriteMaterialComponent(Services.Get<SpriteMaterials>().Tinted with { TextureSampler = new(), Color = Color.Orange }));
    }
}

public class PressStartTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Space to Start", 0.05f, Vector2.UnitY * 0.25f);
    }
}

public class PressContinueTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Esc to Continue", 0.04f, Vector2.UnitY * 0.25f);
    }
}

public class PressRestartTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Space to Play Again", 0.04f, Vector2.UnitY * 0.25f);
    }
}
