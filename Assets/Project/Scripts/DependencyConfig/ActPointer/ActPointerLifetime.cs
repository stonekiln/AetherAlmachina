using AetherAlmachina.ActGauge.Pointer;
using AetherAlmachina.Skill;
using DIecast.Prefabs;
using DIecast.Scopes;

namespace DConfig.ActPointerLife
{
    [MoldArgument(typeof(ActivatedSkillData))]
    [MoldArgument(typeof(PointerSpawnerData))]
    public class ActPointerLifetime : LifetimeObject
    {
        protected override void Install(ContainerInstaller installer)
        {

        }

        protected override void Register(ComponentRegister register)
        {
            register.ComponentInChild<PointerController>();
        }
    }
}