using UniRx;

namespace Solitaire.Services
{
    /// <summary>
    /// 分数服务接口：定义游戏分数的管理操作，包括增加、重置和设置分数。
    /// 此接口为分数系统提供抽象层，用于跟踪和更新游戏得分。
    /// 具体的分数服务实现应注入到此接口，以实现游戏逻辑与分数管理的解耦。
    /// </summary>
    public interface IPointsService
    {
        /// <summary>
        /// 当前分数：响应式整数属性，表示玩家的当前游戏分数。
        /// 此属性可用于UI绑定，实时显示分数变化，并支持撤销/重做操作时的分数调整。
        /// 分数变化会自动通知所有观察者，实现响应式UI更新。
        /// </summary>
        IntReactiveProperty Points { get; }

        /// <summary>
        /// 增加分数：在现有分数基础上增加指定的值。
        /// 正值表示加分，负值表示扣分。用于处理各种游戏操作的得分规则。
        /// 例如：移动卡牌到基础牌堆加分，撤销操作时扣分。
        /// </summary>
        /// <param name="value">要增加（或减少，如果为负）的分数值</param>
        void Add(int value);

        /// <summary>
        /// 重置分数：将分数重置为0。
        /// 通常在开始新游戏、重新开始游戏或重置游戏状态时调用。
        /// 会更新Points响应式属性，并通知所有观察者。
        /// </summary>
        void Reset();

        /// <summary>
        /// 设置分数：将分数设置为指定的值，替换当前分数。
        /// 用于特殊场景下的分数设置，如撤销操作时恢复之前的分数状态。
        /// 会更新Points响应式属性，并通知所有观察者。
        /// </summary>
        /// <param name="value">要设置的分数值</param>
        void Set(int value);
    }
}