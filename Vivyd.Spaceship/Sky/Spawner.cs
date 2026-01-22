using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;

namespace Vivyd.Spaceship;

public class SkySpawnerSystem : EntitySystem
{
    View skyCamera = ViewEntities.All.With<CameraDisplay>().TaggedWith("skyCamera").Create();
    
    readonly float skyOffset;

    public SkySpawnerSystem(float skyOffset)
    {
        this.skyOffset = skyOffset;
    }

    public override void Execute()
    {
        SpawnNew().Add(new GlobalSkyOffset(skyOffset, 1f));

        var skyCamera = GetEntities(this.skyCamera)[0].Get<CameraDisplay>().Camera.Get<Camera>();

        RepeatSky(Services.GetTexture("star_far")!, skyCamera, 80f);
        RepeatSky(Services.GetTexture("star_close")!, skyCamera, 40f);
    }

    void RepeatSky(ITexture sky, Camera skyCamera, float moveSpeed)
    {
        var skySprite = new SpriteTexture(sky);

        for (int i = 0; i < skyCamera.Width / sky.Width; i++)
        {
            for (int j = 0; j <= skyCamera.Height / sky.Height + 1; j++)
            {
                SpawnNew()
                    .Add(new Transform(new Vector2(i * sky.Width, j * sky.Height - moveSpeed * skyOffset)))
                    .Add(new Sprite(skySprite))
                    .Add(new LayerComponent(Services.GetLayer("sky")))
                    .Add(new Sky(moveSpeed, (int)(skyCamera.Height / sky.Height + 1)))
                ;  
            }
        }
    }
}
