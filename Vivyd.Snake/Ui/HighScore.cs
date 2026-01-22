using Vivyd;
using Vivyd.DemoUtils;
using Vivyd.ECS;
using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Rendering;
public record RainbowMaterial(IFragmentShader FragmentShader) : SpriteMaterial(FragmentShader)
{
    public float Time;
    public override void Bind()
    {
        FragmentShader.SetParameters(new Vector4(Time, 0, 0, 0));
    }
}

public class RainbowUpdateSystem : EntitySystem
{
    public override void Execute()
    {
        Services.Get<RainbowMaterial>().Time = Services.Get<Time>().TotalElapsed;
    }
}

public class HighScoreTextSpawnerSystem : UiTextSpawnerSystem
{
    With<ScoreDisplay> scoreDisplay = new();

    public override void Execute()
    {
        var score = GetEntities(scoreDisplay)[0].Get(scoreDisplay).Score;
        var highScore = Services.Get<HighScore>().Score;

        if (!Services.Has<RainbowMaterial>())
        {
            var shader = Services.Get<IAssetBundle>().Get<IFragmentShader>("rainbow")!;
            var rainbow = new RainbowMaterial(shader);

            Services.Add(rainbow);
        }

        if (highScore > score)
        {
            AddUiText(SpawnNew(), $"Score: {score}", 0.05f, Vector2.UnitY * 0.7f);
            AddUiText(SpawnNew(), $"High Score: {highScore}", 0.03f, Vector2.UnitY * 0.7f * 0.9f);
        }
        else
        {
            var rainbow = Services.Get<RainbowMaterial>();

            // drop shadow
            AddUiText(SpawnNew(), $"New High Score: {score}", 0.04f, Vector2.UnitY * 0.7f + Vector2.One * 0.001f,
                Services.Get<SpriteMaterials>().Tinted with { Color = Color.Black, TextureSampler = new() });
            AddUiText(SpawnNew(), $"New High Score: {score}", 0.04f, Vector2.UnitY * 0.7f, rainbow);
        }
    }
}