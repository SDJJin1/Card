using Solitaire.Helpers;
using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 游戏弹窗呈现器：根据游戏弹窗状态控制对应Canvas的显示和隐藏。
    /// 继承自StateReactor<Game.Popup>，自动响应弹窗状态变化。
    /// 每个弹窗类型（选项、匹配、排行榜）应该有自己对应的GamePopupPresenter实例。
    /// </summary>
    public class GamePopupPresenter : StateReactor<Game.Popup>
    {
        // Zenject依赖注入：游戏弹窗状态模型
        [Inject] private readonly GamePopup _gamePopup;

        // Canvas组件引用，用于控制弹窗的可见性
        private Canvas _canvas;

        /// <summary>
        /// 实现抽象属性：返回要观察的状态模型
        /// 由StateReactor基类使用，用于订阅状态变化
        /// </summary>
        protected override StateModel<Game.Popup> Model => _gamePopup;

        private void Awake()
        {
            _canvas = GetComponent<Canvas>();
        }

        /// <summary>
        /// 设置可见性：根据状态变化启用或禁用Canvas
        /// 当游戏弹窗状态与_visibleInStates列表匹配时，Canvas被启用，否则被禁用
        /// </summary>
        /// <param name="isVisible">是否可见</param>
        protected override void SetVisibility(bool isVisible)
        {
            _canvas.enabled = isVisible;
        }
    }
}