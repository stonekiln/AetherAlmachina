using AetherAlmachina.ActGauge.Pointer;
using DIecast.Scopes;

namespace DConfig.ActPointerLife
{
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