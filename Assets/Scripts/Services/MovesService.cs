using UniRx;

namespace Solitaire.Services
{
    /// <summary>
    /// 移动计数服务：管理游戏中的移动次数统计。
    /// 实现IMovesService接口，使用响应式属性跟踪移动次数变化。
    /// 提供增加移动次数和重置移动计数的功能，支持UI实时更新。
    /// </summary>
    public class MovesService : IMovesService
    {
        /// <summary>
        /// 移动次数：响应式整数属性，表示当前游戏中的移动操作总次数。
        /// 初始值为0，通过Increment方法增加，通过Reset方法重置。
        /// 此属性可用于UI绑定，实现移动次数的实时显示。
        /// </summary>
        public IntReactiveProperty Moves { get; } = new();

        /// <summary>
        /// 增加移动次数：将当前移动次数加1。
        /// 通常在玩家执行一个合法移动操作（如移动卡牌、抽牌、重新填充发牌堆）后调用。
        /// 注意：撤销操作通常也会被视为一次移动（取决于游戏规则），因此撤销时也应调用此方法。
        /// </summary>
        public void Increment()
        {
            Moves.Value += 1;
        }

        /// <summary>
        /// 重置移动次数：将移动次数重置为0。
        /// 通常在开始新游戏、重新开始游戏或重置游戏状态时调用。
        /// 此方法会更新Moves响应式属性，并通知所有观察者。
        /// </summary>
        public void Reset()
        {
            Moves.Value = 0;
        }
    }
}