using Vivyd.AssetLoaders;
using Vivyd.AssetSerializers;
using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.DemoUtils;

public record HighScore(int Score)
{
    public int Score = Score;

    public HighScore() : this(0) { }
}

public class HighScoreLoadSystem : EntitySystem
{
    public override void Execute()
    {
        if (File.Exists("Assets/highScore"))
            Services.Set(Services.Get<IDataFileLoader>().Load<HighScore>("Assets/highScore"));
        else Services.Set(new HighScore(0));
    }
}

public class HighScoreSaveSystem : EntitySystem
{
    With<ScoreDisplay> scoreDisplay = new();
    public override void Execute()
    {
        var score = GetEntities(scoreDisplay)[0].Get(scoreDisplay).Score;
        var highScore = Services.Get<HighScore>();

        if (score > highScore.Score)
        {
            highScore.Score = score;
            Services.Get<IDataFileSerializer>().Save("Assets/highScore", highScore);
        }
    }
}