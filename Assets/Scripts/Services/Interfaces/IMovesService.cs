using UniRx;

namespace Solitaire.Services
{
    /// <summary>
    /// 移动计数服务接口：定义游戏移动次数的管理操作。
    /// 此接口为移动计数系统提供抽象层，用于跟踪和更新游戏中的移动操作次数。
    /// 具体的移动计数服务实现应注入到此接口，以实现游戏逻辑与移动计数的解耦。
    /// </summary>
    public interface IMovesService
    {
        /// <summary>
        /// 移动次数：响应式整数属性，表示当前游戏中的移动操作总次数。
        /// 此属性可用于UI绑定，实时显示移动次数，并支持撤销/重做操作时的计数调整。
        /// </summary>
        IntReactiveProperty Moves { get; }

        /// <summary>
        /// 增加移动次数：将移动次数加1。
        /// 通常在玩家执行一个合法移动操作（如移动卡牌、抽牌、重新填充发牌堆）后调用。
        /// 注意：撤销操作通常也会被视为一次移动（取决于游戏规则）。
        /// </summary>
        void Increment();

        /// <summary>
        /// 重置移动次数：将移动次数重置为0。
        /// 通常在开始新游戏、重新开始游戏或重置游戏状态时调用。
        /// </summary>
        void Reset();
    }
}