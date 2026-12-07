using AetherAlmachina.Card.Hand;
using AetherAlmachina.Cost;
using AetherAlmachina.Entities.Faction;
using AetherAlmachina.Entities.Parameter;
using DConfig.EntityLife.Event;
using DIecast.Prefabs;
using DIecast.Scopes;

namespace DConfig.PlayerLife
{
    [MoldArgument(typeof(StatusAsset))]
    public class PlayerLifetime : LifetimeObject
    {
        protected override void Install(ContainerInstaller installer)
        {
            installer.Install<CardEventInstaller>();
            installer.Install<DeckEventInstaller>();
            installer.Install<CommandEventInstaller>();
        }

        protected override void Register(ComponentRegister register)
        {
            register.ComponentInChild<Player>();
            register.ComponentInChild<HandVisualizer>();
            register.ComponentInChild<CostDisplay>();
        }
    }
}
