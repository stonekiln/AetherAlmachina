using AetherAlmachina.ActGauge.Pointer;
using AetherAlmachina.Cost;
using AetherAlmachina.Stage;
using AetherAlmachina.Stage.UI;
using DConfig.StageLife.Event;
using DIecast.Prefabs;
using DIecast.Scopes;

namespace DConfig.StageLife
{
    // Stage の Mold は、StageSettings を引数に取る。Factory で生成するときも、シーンに置いたときも、この宣言で受け取る。
    [MoldArgument(typeof(StageSettingsAsset))]
    public class StageLifetime : LifetimeObject
    {
        protected override void Install(ContainerInstaller installer)
        {
            installer.Install<CostEventInstaller>();
            installer.Install<ActGaugeInstaller>();
            installer.Install<LayoutEventInstaller>();
        }

        protected override void Register(ComponentRegister register)
        {
            register.ComponentInChild<CostManager>();
            register.ComponentInChild<EntitySpawner>();
            register.ComponentInChild<FriendlyPointer>();
            register.ComponentInChild<HostilePointer>();
            register.ComponentInChild<FriendlyLayout>();
            register.ComponentInChild<HostileLayout>();
            register.ComponentInChild<PlayerUIRoot>();
        }
    }
}
