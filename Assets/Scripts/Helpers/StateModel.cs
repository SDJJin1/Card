using System;
using UniRx;

namespace Solitaire.Helpers
{
    /// <summary>
    /// 状态模型基类：提供基于枚举类型的可观察状态管理。
    /// 继承自DisposableEntity，自动管理ReactiveProperty的生命周期。
    /// 用于游戏状态、UI状态等需要响应式状态管理的场景。
    /// </summary>
    /// <typeparam name="T">状态枚举类型</typeparam>
    public abstract class StateModel<T> : DisposableEntity
        where T : Enum
    {
        /// <summary>
        /// 构造函数：使用指定的初始状态初始化状态模型
        /// </summary>
        /// <param name="state">初始状态值</param>
        public StateModel(T state)
        {
            State = new ReactiveProperty<T>(state);
        }

        /// <summary>
        /// 可观察状态属性：提供状态的响应式访问和变更通知
        /// 使用ReactiveProperty确保状态变更时自动通知所有观察者
        /// </summary>
        public ReactiveProperty<T> State { get; private set; }
    }
}
