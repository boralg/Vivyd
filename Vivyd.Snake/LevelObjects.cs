using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.Snake;

public record Solid : Component;

public record SnakePart : Solid;
public record SnakeHead : SnakePart;
public record SnakeBody : SnakePart;
public record SnakeTail : SnakePart;

public record Wall : Solid;

public record Apple : Component;


public record SnakeHeadSprite(ISpriteTexture NormalTexture, ISpriteTexture EatTexture) : Sprite(NormalTexture)
{
    public void SwitchToNormal() => Texture = NormalTexture;
    public void SwitchToEat() => Texture = EatTexture;
}

public record SnakeBodySprite(ISpriteTexture StraightTexture, ISpriteTexture CornerTexture1, ISpriteTexture CornerTexture2) : Sprite(StraightTexture)
{
    public void SwitchToStraight() => Texture = StraightTexture;
    public void SwitchToCorner1() => Texture = CornerTexture1;
    public void SwitchToCorner2() => Texture = CornerTexture2;
}