using AetherAlmachina.Entities.Faction;
using AetherAlmachina.Entities.Parameter;
using DConfig.EntityLife.Event;
using DIecast.Prefabs;
using DIecast.Scopes;

namespace DConfig.EnemyLife
{
    [MoldArgument(typeof(StatusAsset))]
    public class EnemyLifetime : LifetimeObject
    {
        protected override void Install(ContainerInstaller installer)
        {
            installer.Install<CardEventInstaller>();
            installer.Install<DeckEventInstaller>();
            installer.Install<CommandEventInstaller>();
        }

        protected override void Register(ComponentRegister register)
        {
            register.ComponentInChild<Enemy>();
        }
    }
}
