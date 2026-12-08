using AetherAlmachina.Skill;
using DConfig.EntityLife.Event;
using DIecast.Events;
using DIecast.Lifetimes;
using R3;
using System.Collections.Generic;
using Tools.Extensions;

namespace AetherAlmachina.Deck
{
    /// <summary>
    /// それぞれのエンティティのデッキを管理するクラス
    /// </summary>
    public class DeckController
    {
        readonly EventPort<DeckGetEvent> DeckGet;
        readonly DeckDrawEventHub DeckDraw;
        public List<SkillData> Deck { get; private set; }

        public DeckController(EventPort<DeckGetEvent> deckGet, DeckDrawEventHub deckDraw)
        {
            DeckGet = deckGet;
            DeckDraw = deckDraw;
        }

        /// <summary>
        /// 各種イベントの購読を行う
        /// </summary>
        /// <param name="lifetime">イベントの購読期間を決定する</param>
        public void Subscribe(UsageLifetime lifetime)
        {
            DeckGet.Subscribe(log => Deck = log.Deck.Shuffle()).AddTo(lifetime);
            DeckDraw.AsObservable().Subscribe(log => new(Draw(log.Count))).AddTo(lifetime);
        }
        /// <summary>
        /// カードをドローする
        /// </summary>
        /// <param name="count">カードを引く枚数</param>
        /// <returns>ドローしたカード。山札の残りが足りないときは、残っている枚数だけ返す</returns>
        List<SkillData> Draw(int count)
        {
            // 山札切れで例外にしないため、引ける枚数に切り詰める。切れたときの補充ルールは仕様が決まるまで持たない
            int drawCount = System.Math.Min(count, Deck.Count);
            List<SkillData> drawCards = Deck.GetRange(0, drawCount);
            Deck = Deck.GetRange(drawCount, Deck.Count - drawCount);
            return drawCards;
        }
    }
}