using Vivyd.ECS;
using Vivyd.Audio;

namespace Vivyd.Spaceship;

public class SoundPlaySystem : OnDestroySystem
{
    string soundName;
    IAudio audio;

    public SoundPlaySystem(string soundName)
    {
        this.soundName = soundName;
    }

    protected override void OnInitialize()
    {
        base.OnInitialize();
        audio = Services.Get<IAssetBundle>().Get<IAudio>(soundName)!;
    }

    public override void Execute(Entity e)
    {
        audio.Play();
    }
}