using System;
using System.Collections.Generic;
using Solitaire.Models;
using Solitaire.Presenters;

namespace Solitaire.Services
{
    /// <summary>
    /// 卡牌生成器服务：负责管理卡牌的生成、回收和复制，使用Zenject对象池优化性能。
    /// 实现ICardSpawner接口，提供卡牌对象的创建、回收和复制功能。
    /// 维护一副完整的52张牌，支持快速生成和回收，以及用于提示动画的临时卡牌副本。
    /// </summary>
    public class CardSpawner : ICardSpawner
    {
        // Zenject工厂：用于创建卡牌呈现器实例
        private readonly CardPresenter.Factory _factory;

        // 临时副本列表：用于存储提示动画中使用的卡牌副本，避免频繁创建和销毁
        private readonly IList<CardPresenter> _tempCopies;

        /// <summary>
        /// 构造函数：初始化卡牌生成器，接收Zenject工厂注入
        /// 创建临时副本列表，用于重用卡牌副本，减少GC
        /// </summary>
        /// <param name="factory">卡牌呈现器工厂，用于创建卡牌实例</param>
        public CardSpawner(CardPresenter.Factory factory)
        {
            _factory = factory;
            _tempCopies = new List<CardPresenter>();
        }

        /// <summary>
        /// 已生成卡牌列表：包含游戏中所有活跃的卡牌呈现器
        /// 初始容量为52，对应一副标准扑克牌的数量
        /// </summary>
        public IList<CardPresenter> Cards { get; } = new List<CardPresenter>(52);

        /// <summary>
        /// 生成所有卡牌：创建一副完整的52张扑克牌（4种花色×13种点数）
        /// 使用嵌套循环遍历所有花色和点数枚举值，生成所有卡牌组合
        /// </summary>
        public void SpawnAll()
        {
            // 遍历所有花色（黑桃、梅花、红心、方块）
            foreach (Card.Suits suit in Enum.GetValues(typeof(Card.Suits)))
            // 遍历所有点数（A、2、3...K）
            foreach (Card.Types type in Enum.GetValues(typeof(Card.Types)))
                Cards.Add(Spawn(suit, type));
        }

        /// <summary>
        /// 回收所有卡牌：销毁所有已生成的卡牌呈现器并清空列表
        /// 调用每个卡牌的Dispose方法将其返回到对象池，减少GC压力
        /// </summary>
        public void DespawnAll()
        {
            // 回收所有卡牌
            foreach (var card in Cards)
                card.Dispose();

            // 清空列表
            Cards.Clear();
        }

        /// <summary>
        /// 生成单张卡牌：根据指定的花色和点数创建一张卡牌呈现器
        /// 使用Zenject工厂从对象池获取或创建新的卡牌实例
        /// </summary>
        /// <param name="suit">卡牌花色</param>
        /// <param name="type">卡牌点数</param>
        /// <returns>新创建的卡牌呈现器</returns>
        public CardPresenter Spawn(Card.Suits suit, Card.Types type)
        {
            return _factory.Create(suit, type);
        }

        /// <summary>
        /// 回收单张卡牌：将指定的卡牌呈现器返回到对象池
        /// 从卡牌列表中移除该卡牌，避免重复使用
        /// </summary>
        /// <param name="card">要回收的卡牌呈现器</param>
        public void Despawn(CardPresenter card)
        {
            // 错误处理：确保卡牌不为空
            if (card == null)
                return;

            // 回收卡牌到对象池
            card.Dispose();

            // 如果卡牌在列表中，则移除
            if (Cards.Contains(card))
                Cards.Remove(card);
        }

        /// <summary>
        /// 创建多张卡牌的副本：批量创建卡牌副本，用于提示动画
        /// 重用临时副本列表，减少列表创建开销，副本设置为半透明以区分
        /// </summary>
        /// <param name="cards">要复制的卡牌模型列表</param>
        /// <returns>卡牌呈现器副本列表，透明度为0.5</returns>
        public IList<CardPresenter> MakeCopies(IList<Card> cards)
        {
            _tempCopies.Clear();

            for (var i = 0; i < cards.Count; i++)
                _tempCopies.Add(MakeCopy(cards[i]));

            return _tempCopies;
        }

        /// <summary>
        /// 创建单张卡牌的副本：复制指定卡牌的外观和状态，用于提示动画
        /// 副本设置为半透明（Alpha=0.5），以便与真实卡牌区分
        /// </summary>
        /// <param name="card">要复制的卡牌模型</param>
        /// <returns>卡牌呈现器副本，透明度为0.5</returns>
        public CardPresenter MakeCopy(Card card)
        {
            // 创建卡牌副本（相同的花色和点数）
            var copy = Spawn(card.Suit, card.Type);
            
            // 复制卡牌的位置、朝向和渲染顺序
            copy.transform.position = card.Position.Value;
            copy.Flip(card.IsFaceUp.Value);

            // 复制卡牌模型的状态，并设置为半透明
            copy.Card.IsFaceUp.Value = card.IsFaceUp.Value;
            copy.Card.Position.Value = card.Position.Value;
            copy.Card.Order.Value = card.Order.Value;
            copy.Card.Alpha.Value = 0.5f;

            return copy;
        }
    }
}