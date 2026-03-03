using System.Collections.Generic;
using Solitaire.Models;
using Solitaire.Presenters;

namespace Solitaire.Services
{
    /// <summary>
    /// 卡牌生成器接口：定义卡牌的生成、复制和销毁操作。
    /// 此接口为卡牌对象池提供抽象层，用于管理卡牌的生成和回收，以提高性能。
    /// 具体的卡牌生成器实现应注入到此接口，以实现游戏逻辑与卡牌对象管理的解耦。
    /// </summary>
    public interface ICardSpawner
    {
        /// <summary>
        /// 已生成卡牌列表：获取当前所有已生成的卡牌呈现器。
        /// 该列表包含游戏中使用的所有卡牌，用于重置或重新洗牌等操作。
        /// </summary>
        IList<CardPresenter> Cards { get; }

        /// <summary>
        /// 生成单张卡牌：根据指定的花色和点数创建一张卡牌的呈现器。
        /// 通常从对象池中获取或实例化一个新的卡牌游戏对象，并初始化其模型和视图。
        /// </summary>
        /// <param name="suit">卡牌花色</param>
        /// <param name="type">卡牌点数</param>
        /// <returns>卡牌呈现器实例</returns>
        CardPresenter Spawn(Card.Suits suit, Card.Types type);

        /// <summary>
        /// 生成所有卡牌：创建一副完整的52张扑克牌。
        /// 按照标准扑克牌组合（4种花色×13种点数）生成所有卡牌，用于游戏初始化。
        /// </summary>
        void SpawnAll();

        /// <summary>
        /// 回收单张卡牌：将指定的卡牌呈现器回收到对象池中。
        /// 卡牌模型会被重置，游戏对象可能被禁用或返回对象池，以便重用。
        /// </summary>
        /// <param name="card">要回收的卡牌呈现器</param>
        void Despawn(CardPresenter card);

        /// <summary>
        /// 回收所有卡牌：将所有已生成的卡牌呈现器回收到对象池中。
        /// 通常在游戏结束或重新开始时调用，用于清理所有卡牌。
        /// </summary>
        void DespawnAll();

        /// <summary>
        /// 创建单张卡牌的副本：根据指定的卡牌模型创建一个临时的卡牌呈现器副本。
        /// 此副本通常用于提示动画，不会被添加到游戏牌堆中。
        /// </summary>
        /// <param name="card">要复制的卡牌模型</param>
        /// <returns>卡牌呈现器副本</returns>
        CardPresenter MakeCopy(Card card);

        /// <summary>
        /// 创建多张卡牌的副本：根据指定的卡牌模型列表创建一组临时的卡牌呈现器副本。
        /// 用于批量复制卡牌，例如在提示动画中显示一叠可移动的卡牌。
        /// </summary>
        /// <param name="cards">要复制的卡牌模型列表</param>
        /// <returns>卡牌呈现器副本列表</returns>
        IList<CardPresenter> MakeCopies(IList<Card> cards);
    }
}