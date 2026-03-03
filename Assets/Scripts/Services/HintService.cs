using System.Collections.Generic;
using Solitaire.Models;

namespace Solitaire.Services
{
    /// <summary>
    /// 提示服务：分析当前游戏状态，为玩家提供有效的移动提示。
    /// 实现IHintService接口，包含查找卡牌有效移动、检查牌堆接受性和生成提示的方法。
    /// 按照特定优先级搜索提示：先检查桌面牌堆，然后弃牌堆顶部，最后是抽牌提示。
    /// </summary>
    public class HintService : IHintService
    {
        // 游戏实例引用，用于访问所有牌堆和卡牌
        private readonly Game _game;

        /// <summary>
        /// 构造函数：注入游戏实例，以便访问游戏状态和牌堆
        /// </summary>
        /// <param name="game">游戏逻辑控制器</param>
        public HintService(Game game)
        {
            _game = game;
        }

        /// <summary>
        /// 查找卡牌的有效移动：在基础牌堆和桌面牌堆中查找卡牌可以移动到的合法位置
        /// 优先检查基础牌堆，如果未找到则检查桌面牌堆
        /// </summary>
        /// <param name="card">要查找移动的卡牌</param>
        /// <returns>如果可以移动，返回目标牌堆；否则返回null</returns>
        public Pile FindValidMove(Card card)
        {
            if (card == null)
                return null;

            // 优先检查基础牌堆（得分更高）
            var pileTarget = CheckPilesForMove(_game.PileFoundations, card);

            // 如果基础牌堆没有合适位置，则检查桌面牌堆
            if (pileTarget == null)
                pileTarget = CheckPilesForMove(_game.PileTableaus, card);

            return pileTarget;
        }

        /// <summary>
        /// 检查牌堆列表的接受性：在指定的牌堆列表中查找第一个可以接受卡牌的牌堆
        /// 使用线性搜索，返回第一个符合条件的牌堆
        /// </summary>
        /// <param name="piles">要检查的牌堆列表</param>
        /// <param name="card">要检查移动合法性的卡牌</param>
        /// <returns>第一个可以接受卡牌的牌堆，如果没有则返回null</returns>
        public Pile CheckPilesForMove(IList<Pile> piles, Card card)
        {
            // 遍历牌堆列表，返回第一个可以接受此卡牌的牌堆
            for (var i = 0; i < piles.Count; i++)
            {
                var pile = piles[i];

                if (pile.CanAddCard(card))
                    return pile;
            }

            return null;
        }

        /// <summary>
        /// 获取提示：分析当前游戏状态，生成一个有效的移动提示
        /// 按照以下优先级搜索提示：
        /// 1. 桌面牌堆中的可移动卡牌
        /// 2. 弃牌堆顶部的可移动卡牌
        /// 3. 从发牌堆抽牌的提示
        /// 如果没有可用的提示，则返回null
        /// </summary>
        /// <returns>包含卡牌和目标牌堆的提示对象，如果没有提示则返回null</returns>
        public Hint GetHint()
        {
            Hint hint = null;

            // 优先检查桌面牌堆中的卡牌是否可以移动
            for (var i = 0; i < _game.PileTableaus.Count; i++)
            {
                var pileTableau = _game.PileTableaus[i];

                for (var j = 0; j < pileTableau.Cards.Count; j++)
                    if (TryGenerateMoveHint(pileTableau.Cards[j], out hint))
                        return hint;
            }

            // 然后检查弃牌堆顶部的卡牌是否可以移动
            if (
                _game.PileWaste.HasCards && TryGenerateMoveHint(_game.PileWaste.TopCard(), out hint)
            )
                return hint;

            // 最后检查是否可以抽牌（发牌堆有牌且顶部卡牌可抽取）
            if (_game.PileStock.HasCards && _game.PileStock.TopCard().IsDrawable)
                hint = new Hint { Card = _game.PileStock.TopCard(), Pile = _game.PileWaste };

            return hint;
        }

        /// <summary>
        /// 尝试生成移动提示：检查指定卡牌是否可以移动，如果可以则创建提示对象
        /// 需要卡牌不为空、可移动，且能找到有效的目标牌堆
        /// </summary>
        /// <param name="card">要检查的卡牌</param>
        /// <param name="hint">输出的提示对象，如果生成成功则不为null</param>
        /// <returns>如果成功生成提示返回true，否则返回false</returns>
        private bool TryGenerateMoveHint(Card card, out Hint hint)
        {
            hint = null;

            if (card == null || !card.IsMoveable)
                return false;

            var pile = FindValidMove(card);

            if (pile == null)
                return false;

            hint = new Hint { Card = card, Pile = pile };

            return true;
        }
    }
}