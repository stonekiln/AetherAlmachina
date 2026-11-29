using DConfig.EntityLife.Event;
using DIecast.Editor.Processing;
using DIecast.Events;
using NUnit.Framework;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.UnityLinker;
using VContainer;

namespace DIecast.Editor
{
    /// <summary>
    /// ゲームのイベント Hub に依存する検査。SPELs-DIecast 自体の EventHub の検査は、専用リポジトリ（stonekiln/SPELs-DIecast）にある。
    /// </summary>
    public class GameEventHubTests
    {
        [Test]
        public void EntityInstallerRegistersTheWholeInteractionTree()
        {
            ContainerBuilder builder = new();
            new CommandEventInstaller().Install(builder);
            Assert.That(builder.Count, Is.EqualTo(18));

            using IObjectResolver container = builder.Build();
            InteractionEventHub interaction = container.Resolve<InteractionEventHub>();
            Assert.That(interaction.LockOn, Is.SameAs(container.Resolve<LockOnEventHub>().Request));
            Assert.That(interaction.ResourceUpdate.HP.Request,
                Is.SameAs(container.Resolve<EventPort<HPUpdateRequestEvent>>()));
            Assert.That(interaction.ResourceUpdate.Cost.Response,
                Is.SameAs(container.Resolve<EventPort<CostUpdateResponseEvent>>()));
        }

        [Test]
        public void DeckDrawExchangerUsesInheritedPrivateInjectMethod()
        {
            ContainerBuilder builder = new();
            builder.RegisterEventHub<DeckDrawEventHub>();
            using IObjectResolver container = builder.Build();
            DeckDrawEventHub deck = container.Resolve<DeckDrawEventHub>();
            Assert.That(deck.Request, Is.SameAs(container.Resolve<EventPort<DeckDrawRequestEvent>>()));
            Assert.That(deck.Response, Is.SameAs(container.Resolve<EventPort<DeckDrawResponseEvent>>()));
        }

        [Test]
        public void LinkerCallbackIncludesTheGameHubs()
        {
            string generatedPath = new EventHubLinkerProcessor().GenerateAdditionalLinkXmlFile(
                null, new UnityLinkerBuildPipelineData(EditorUserBuildSettings.activeBuildTarget, string.Empty));
            string[] preservedNames = XDocument.Load(generatedPath).Descendants("type")
                .Select(element => (string)element.Attribute("fullname")).ToArray();
            Assert.That(preservedNames, Does.Contain(typeof(InteractionEventHub).FullName));
            Assert.That(preservedNames, Does.Contain(typeof(DeckDrawEventHub).FullName));
        }
    }
}
