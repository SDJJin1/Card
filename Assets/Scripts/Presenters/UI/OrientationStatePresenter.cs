using Solitaire.Helpers;
using Solitaire.Models;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 屏幕方向状态呈现器：根据当前屏幕方向控制游戏对象的可见性。
    /// 继承自StateReactor<Orientation>，自动响应屏幕方向状态变化。
    /// 通过Inspector配置_visibleInStates列表，决定在哪些方向下显示游戏对象。
    /// 用于创建只在特定屏幕方向（竖屏或横屏）下显示的UI元素。
    /// </summary>
    public class OrientationStatePresenter : StateReactor<Orientation>
    {
        /// <summary>
        /// Zenject依赖注入：屏幕方向状态模型
        /// 用于订阅屏幕方向（竖屏、横屏、未知）的变化
        /// </summary>
        [Inject]
        private readonly OrientationState _orientationState;

        /// <summary>
        /// 实现抽象属性：返回要观察的屏幕方向状态模型
        /// 由StateReactor基类使用，用于订阅方向状态变化
        /// </summary>
        protected override StateModel<Orientation> Model => _orientationState;

        /// <summary>
        /// 设置可见性：根据状态变化激活或禁用游戏对象
        /// 当屏幕方向状态与_visibleInStates列表匹配时，游戏对象被激活，否则被禁用
        /// </summary>
        /// <param name="isVisible">是否可见（由基类根据状态匹配计算）</param>
        protected override void SetVisibility(bool isVisible)
        {
            gameObject.SetActive(isVisible);
        }
    }
}
