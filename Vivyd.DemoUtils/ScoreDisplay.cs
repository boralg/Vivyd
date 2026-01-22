using Vivyd.ECS.Standard;
using Vivyd.TextRendering;

namespace Vivyd.DemoUtils;

public record ScoreDisplay(int Score, ISizedFont Font) : TextComponent(Score.ToString(), Font)
{
    int score = Score;
    public int Score { get => score; set { score = value; Text = score.ToString(); } }
}