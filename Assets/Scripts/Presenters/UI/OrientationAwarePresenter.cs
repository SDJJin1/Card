using Solitaire.Models;
using UniRx;
using UnityEngine;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 屏幕方向感知呈现器基类：提供屏幕方向变化的响应式处理框架。
    /// 抽象类，派生类需要实现OnOrientationChanged方法来响应横屏/竖屏切换。
    /// 通过订阅OrientationState的变化，自动通知派生类进行布局调整。
    /// </summary>
    public abstract class OrientationAwarePresenter : MonoBehaviour
    {
        /// <summary>
        /// Zenject依赖注入：屏幕方向状态，用于获取当前设备方向并响应方向变化。
        /// protected访问修饰符允许派生类访问此字段。
        /// </summary>
        [Inject]
        protected readonly OrientationState _orientation;

        protected virtual void Start()
        {
            // 订阅方向状态变化，当方向改变时调用OnOrientationChanged方法
            _orientation
                .State.Subscribe(orientation =>
                    OnOrientationChanged(orientation == Orientation.Landscape)
                )
                .AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：当设备方向从竖屏变为横屏或反之亦然时调用。
        /// 抽象方法，派生类必须实现此方法来处理方向变化时的UI布局调整。
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式（true表示横屏，false表示竖屏）</param>
        protected abstract void OnOrientationChanged(bool isLandscape);
    }
}
