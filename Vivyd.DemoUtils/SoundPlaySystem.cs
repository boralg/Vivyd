using Vivyd.Audio;
using Vivyd.ECS.Systems;

namespace Vivyd.DemoUtils;

public class SoundPlaySystem : EntitySystem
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

    public override void Execute()
    {
        audio.Play();
    }
}
