using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace Solitaire.Helpers
{
    /// <summary>
    /// 状态反应器基类：根据指定的状态控制游戏对象的可见性。
    /// 抽象类，需要派生类提供具体的状态模型和可见性设置实现。
    /// 使用响应式编程模式，当状态变化时自动更新可见性。
    /// </summary>
    /// <typeparam name="T">状态枚举类型</typeparam>
    public abstract class StateReactor<T> : MonoBehaviour
        where T : Enum
    {
        /// <summary>
        /// 可见状态列表：定义在此列表中的状态下，游戏对象应保持可见
        /// </summary>
        [Tooltip("List of states in which this object should be visible.")]
        [SerializeField]
        private List<T> _visibleInStates;

        /// <summary>
        /// 状态模型：提供当前状态的响应式访问
        /// 派生类必须实现此属性以提供具体的状态模型实例
        /// </summary>
        protected abstract StateModel<T> Model { get; }

        /// <summary>
        /// Start生命周期：初始化状态订阅，当状态变化时自动更新可见性
        /// </summary>
        private void Start()
        {
            // 订阅状态变化，当状态变更时重新计算并设置可见性
            Model.State.Subscribe(state => SetVisibility(IsVisible(state))).AddTo(this);
        }

        /// <summary>
        /// 设置可见性抽象方法：派生类需要实现具体的可见性设置逻辑
        /// 例如激活/禁用游戏对象，或控制CanvasGroup的alpha值等
        /// </summary>
        /// <param name="isVisible">是否可见</param>
        protected abstract void SetVisibility(bool isVisible);

        /// <summary>
        /// 判断当前状态是否应使游戏对象可见
        /// </summary>
        /// <param name="state">当前状态</param>
        /// <returns>如果当前状态在可见状态列表中，返回true；否则返回false</returns>
        private bool IsVisible(T state)
        {
            // 错误处理：如果状态为空则返回不可见
            if (state == null)
                return false;

            // 检查当前状态是否在可见状态列表中
            return _visibleInStates.Contains(state);
        }
    }
}
