using System.Collections.Generic;
using Solitaire.Models;

namespace Solitaire.Services
{
    /// <summary>
    /// 提示服务接口：定义游戏提示功能的操作，包括查找合法移动和获取下一步提示。
    /// 此接口为提示系统提供抽象层，用于在游戏中向玩家提供可能的移动建议。
    /// 具体的提示服务实现应注入到此接口，以实现游戏逻辑与提示算法的解耦。
    /// </summary>
    public interface IHintService
    {
        /// <summary>
        /// 检查卡牌在牌堆列表中的合法移动：在指定的牌堆列表中查找卡牌可以移动到的第一个合法牌堆。
        /// 通常用于检查卡牌是否可以移动到基础牌堆或其他桌面牌堆。
        /// </summary>
        /// <param name="piles">要检查的牌堆列表（如所有基础牌堆或所有桌面牌堆）</param>
        /// <param name="card">要检查移动合法性的卡牌</param>
        /// <returns>如果可以移动，返回目标牌堆；否则返回null</returns>
        Pile CheckPilesForMove(IList<Pile> piles, Card card);

        /// <summary>
        /// 查找卡牌的合法移动：在游戏的所有可能目标牌堆中查找卡牌可以移动到的合法牌堆。
        /// 搜索所有基础牌堆和桌面牌堆，返回第一个找到的合法移动目标。
        /// </summary>
        /// <param name="card">要查找移动的卡牌</param>
        /// <returns>如果可以移动，返回目标牌堆；否则返回null</returns>
        Pile FindValidMove(Card card);

        /// <summary>
        /// 获取提示：分析当前游戏状态，返回一个有效的移动提示。
        /// 提示包含要移动的卡牌和目标牌堆，用于指导玩家进行下一步操作。
        /// 如果没有可用的移动提示，则返回null。
        /// </summary>
        /// <returns>包含卡牌和目标牌堆的提示对象，如果没有提示则返回null</returns>
        Hint GetHint();
    }
}