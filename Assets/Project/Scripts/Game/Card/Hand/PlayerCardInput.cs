using DConfig.EntityLife.Event;
using DIecast.Events;
using DIecast.Lifetimes;
using DIecast.Scopes;
using UnityEngine;

namespace AetherAlmachina.Card.Hand
{
    /// <summary>プレイヤーの使用期間中だけ、決定入力をその手札の実行イベントに変換する。</summary>
    public sealed class PlayerCardInput : MonoBehaviour, ISubscriberComponent
    {
        const string GameplayMap = "Gameplay";
        const string ConfirmAction = GameplayMap + "/Confirm";
        InputMapLeases leases;
        EventPort<CardInvokeEvent> cardInvoke;

        public void Injection(InjectableResolver resolver)
        {
            resolver.Inject(out leases);
            resolver.Inject(out cardInvoke);
        }

        public void Subscribe(SubscriptionContext context)
        {
            leases.Subscribe(leases.Find(ConfirmAction), (phase, _) =>
            {
                if (phase == InputPhase.Performed) cardInvoke.OnNext(new());
            }).AddTo(context.Lifetime);

            context.Subscribed.Subscribe(() => leases.Acquire(GameplayMap).AddTo(context.Lifetime));
        }
    }
}
