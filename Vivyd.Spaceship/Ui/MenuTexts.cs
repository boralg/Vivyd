using Vivyd;
using Vivyd.DemoUtils;
using Vivyd.ECS.Standard;
using Vivyd.Rendering;

public class TitleTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
         AddUiText(SpawnNew(), "Spaceship", 0.08f, Vector2.UnitY * 0.6f)
            .Add(new SpriteMaterialComponent(Services.Get<SpriteMaterials>().Tinted with { TextureSampler = new(), Color = Color.LightBlue }));
    }
}

public class PressStartTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Click to Start", 0.03f, Vector2.UnitY * 0.35f);
    }
}

public class PressContinueTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Esc to Continue", 0.03f, Vector2.UnitY * 0.35f);
    }
}

public class PressRestartTextSpawnerSystem : UiTextSpawnerSystem
{
    public override void Execute()
    {
        AddUiText(SpawnNew(), "Click to Play Again", 0.03f, Vector2.UnitY * 0.35f);
    }
}
