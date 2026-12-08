using AetherAlmachina.Card.Object;
using AetherAlmachina.Skill;
using DIecast.Prefabs;
using DIecast.Scopes;

namespace DConfig.CardLife
{
    // カードは HandVisualizer がスキルごとにプールから生成する。引数は PooledFactory<Func<SkillData, CardBase>> と一致させる。
    [MoldArgument(typeof(SkillData))]
    public class CardLifetime : LifetimeObject
    {
        protected override void Install(ContainerInstaller builder)
        {

        }

        protected override void Register(ComponentRegister register)
        {
            register.ComponentInChild<CardBase>();
            register.ComponentInChild<CardSelector>();
            register.ComponentInChild<CardDesign>();
        }
    }
}