using UniRx;
using UnityEngine;

namespace Solitaire.Services
{
    /// <summary>
    /// 分数服务：管理游戏中的得分，使用响应式属性实时更新分数。
    /// 实现IPointsService接口，提供分数设置、增加、重置和获取功能。
    /// 使用Mathf.Max确保分数不会低于0，避免负分出现。
    /// </summary>
    public class PointsService : IPointsService
    {
        /// <summary>
        /// 当前分数：响应式整数属性，表示玩家的当前游戏分数。
        /// 初始值为0，通过Set、Add和Reset方法更新。
        /// 此属性可用于UI绑定，实现分数的实时显示。
        /// </summary>
        public IntReactiveProperty Points { get; } = new();

        /// <summary>
        /// 设置分数：将分数设置为指定的值，替换当前分数。
        /// 用于特殊场景下的分数设置，如撤销操作时恢复之前的分数状态。
        /// 此方法会更新Points响应式属性，并通知所有观察者。
        /// </summary>
        /// <param name="value">要设置的分数值</param>
        public void Set(int value)
        {
            Points.Value = value;
        }

        /// <summary>
        /// 增加分数：在现有分数基础上增加指定的值。
        /// 正值表示加分，负值表示扣分。使用Mathf.Max确保分数不会低于0。
        /// 例如：移动卡牌到基础牌堆加分，撤销操作时扣分（可能扣至0分，不会出现负分）。
        /// </summary>
        /// <param name="value">要增加（或减少，如果为负）的分数值</param>
        public void Add(int value)
        {
            Set(Mathf.Max(Points.Value + value, 0));
        }

        /// <summary>
        /// 重置分数：将分数重置为0。
        /// 通常在开始新游戏、重新开始游戏或重置游戏状态时调用。
        /// 此方法会更新Points响应式属性，并通知所有观察者。
        /// </summary>
        public void Reset()
        {
            Set(0);
        }
    }
}