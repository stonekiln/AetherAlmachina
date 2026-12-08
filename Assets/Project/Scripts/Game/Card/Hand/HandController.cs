using AetherAlmachina.Entities;
using AetherAlmachina.Entities.Faction;
using AetherAlmachina.Skill;
using DConfig.EntityLife.Event;
using DConfig.StageLife.Event;
using DIecast.Events;
using DIecast.Scopes;
using DIecast.Lifetimes;
using R3;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AetherAlmachina.Card.Hand
{
    /// <summary>
    /// 手札を制御するためのクラス
    /// </summary>
    public class HandController : MonoBehaviour, ISubscriberComponent
    {
        const int HandLimit = 5;
        const int Stack = 1;
        const int Chain = 2;
        [field: SerializeField] HandPowerTable HandPowerTable { get; set; }
        DeckDrawEventHub DeckDraw;
        CardActiveEventHub CardActive;
        EventPort<SkillActivateEvent> SkillActivate;
        IEntityInteraction owner;
        List<int> selectedIndex;
        int Type => GetHandType();
        public List<ICardData> Hand { get; private set; }

        public virtual void Injection(InjectableResolver resolver)
        {
            resolver.Inject(out DeckDraw);
            resolver.Inject(out CardActive);
            resolver.Inject(out SkillActivate);
            owner = resolver.GetComponent<Player>();
            resolver.Injected.Subscribe(Initialize);
        }

        public void Initialize()
        {
            selectedIndex = new();
            Hand = new();
        }

        public void Subscribe(SubscriptionContext context)
        {
            DeckDraw.Response.Subscribe(log => Hand = AddHand(log.DrawCard)).AddTo(context.Lifetime);
            CardActive.Select.Subscribe(log => log.Data.SetSelect(Select(log.Index))).AddTo(context.Lifetime);
            CardActive.Cancel.Subscribe(log => log.Data.SetSelect(!SelectCancel(log.Index))).AddTo(context.Lifetime);
            CardActive.Invoke.Subscribe(_ => Invoke()).AddTo(context.Lifetime);
            context.Subscribed.Subscribe(Activate);
        }

        public void Activate()
        {
            Debug.Log("カードをドローします");
            Draw(HandLimit);
        }

        /// <summary>
        /// カードを引く
        /// </summary>
        /// <param name="count">引く枚数</param>
        void Draw(int count)
        {
            DeckDraw.Request.OnNext(new(count));
        }
        /// <summary>
        /// カードを手札に追加する
        /// </summary>
        /// <param name="skills">追加するスキル</param>
        protected virtual List<ICardData> AddHand(List<SkillData> skills)
        {
            return Hand.Concat(skills.Select(skill => new CardData(skill))).OrderBy(card => card.SkillData.Cost).ToList();
        }
        /// <summary>
        /// カードを消費する
        /// </summary>
        protected virtual List<ICardData> RemoveHand()
        {
            return Hand.Where(card => !card.IsSelect).ToList();
        }
        /// <summary>
        /// 選択したカードを実行する
        /// </summary>
        public void Invoke()
        {
            int selectedCount = selectedIndex.Count;
            if (selectedCount == 0) return;

            int costSum = (int)MathF.Ceiling(selectedIndex.Aggregate(0, (previous, current) => previous + Hand[current].SkillData.Cost) / (float)selectedCount);
            if (costSum <= owner.Status.Resource.Cost)
            {
                owner.Interaction.ResourceUpdate.Cost.Request.OnNext(new(-costSum));
                float handPower = HandPowerTable.Get(Type, selectedCount);
                foreach (SkillData skill in selectedIndex.Select(index => Hand[index].SkillData))
                {
                    SkillActivate.OnNext(new(new(skill, handPower)));
                }
                Hand = RemoveHand();
                Draw(selectedCount);
                selectedIndex = new();
            }
            else
            {
                Debug.Log("コストが足りません");
            }
        }
        /// <summary>
        /// カードを選択状態にする
        /// </summary>
        /// <param name="action">追加するスキル</param>
        /// <param name="index">そのスキルが手札の何番目にあるか</param>
        /// <returns>正常終了したかどうか</returns>
        bool Select(int index)
        {
            switch (SetSelectType(index))
            {
                case 0:
                    return false;
                case 1:
                    selectedIndex.Add(index);
                    break;
                case 2:
                    selectedIndex.Insert(0, index);
                    break;
            }
            return true;
        }
        /// <summary>
        /// カードを選択解除する
        /// </summary>
        /// <param name="index">削除するスキルがその手札の何番目にあるか</param>
        /// <returns>正常終了したかどうか</returns>
        bool SelectCancel(int index)
        {
            if (Type == Chain && selectedIndex.First() != index && selectedIndex.Last() != index)
            {
                return false;
            }
            return selectedIndex.Remove(index);
        }
        //選択されたカードが、どのように連結できるかを返す
        int SetSelectType(int index)
        {
            //まだ何も選択されていないなら
            if (selectedIndex.Count == 0)
            {
                return 1;
            }
            //末尾と同じかつStackならば1(末尾)を返す
            if (Hand[selectedIndex.Last()].SkillData.Cost == Hand[index].SkillData.Cost && Type == Stack)
            {
                return 1;
            }
            if (selectedIndex.Count == 1 || Type == Chain)
            {
                //末尾よりも一つ大きいコストならば1(末尾)を返す
                if (Hand[selectedIndex.Last()].SkillData.Cost + 1 == Hand[index].SkillData.Cost)
                {
                    return 1;
                }
                //先頭よりも一つ小さいコストならば2(先頭)を返す
                if (Hand[selectedIndex.First()].SkillData.Cost - 1 == Hand[index].SkillData.Cost)
                {
                    return 2;
                }
            }
            //いずれも該当しないならば連結不可(0)を返す
            return 0;
        }
        /// <summary>
        /// 現在の役の種類を判定する
        /// </summary>
        /// <returns>判定結果</returns>
        int GetHandType()
        {
            if (selectedIndex.Count <= 1)
            {
                return Stack;
            }
            return selectedIndex.GroupBy(cardIndex => Hand[cardIndex].SkillData.Cost).Count() == 1 ? Stack : Chain;
        }
    }
}
