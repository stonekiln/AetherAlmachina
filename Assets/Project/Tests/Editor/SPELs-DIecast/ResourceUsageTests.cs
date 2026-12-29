using AetherAlmachina.Entities.Parameter;
using DConfig.EntityLife.Event;
using DIecast.Events;
using DIecast.Lifetimes;
using NUnit.Framework;
using VContainer;

namespace DIecast.Editor
{
    public class ResourceUsageTests
    {
        [Test]
        public void ResourceUpdatesStopWithUsageAndDoNotReachTheNextInstance()
        {
            ContainerBuilder builder = new();
            builder.RegisterEventHub<ResourceUpdateEventHub>();
            using IObjectResolver container = builder.Build();
            ResourceUpdateEventHub events = container.Resolve<ResourceUpdateEventHub>();
            ResourceStatusParameter previous = new();
            using (UsageLifetime first = new())
            {
                previous.Subscribe(events, first);
                events.Cost.Request.OnNext(new(5));
                events.HP.Request.OnNext(new(10));
                Assert.That((previous.Cost, previous.HitPoint), Is.EqualTo((5, 10)));
            }
            ResourceStatusParameter current = new();
            using UsageLifetime second = new();
            current.Subscribe(events, second);
            events.Cost.Request.OnNext(new(2));
            events.HP.Request.OnNext(new(20));
            Assert.That((previous.Cost, previous.HitPoint), Is.EqualTo((5, 10)));
            Assert.That((current.Cost, current.HitPoint), Is.EqualTo((2, 20)));
        }
    }
}
