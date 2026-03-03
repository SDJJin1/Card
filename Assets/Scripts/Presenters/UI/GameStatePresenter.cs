using Solitaire.Helpers;
using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 游戏状态呈现器：根据游戏状态控制对应Canvas的显示和隐藏。
    /// 继承自StateReactor<Game.State>，自动响应游戏状态变化。
    /// 每个游戏状态（主页、发牌中、游戏中、暂停、胜利）应该有自己对应的GameStatePresenter实例。
    /// [RequireComponent(typeof(Canvas))]确保游戏对象上存在Canvas组件。
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class GameStatePresenter : StateReactor<Game.State>
    {
        // Zenject依赖注入：游戏状态模型
        [Inject] private readonly GameState _gameState;

        // Canvas组件引用，用于控制UI的可见性
        private Canvas _canvas;

        /// <summary>
        /// 实现抽象属性：返回要观察的状态模型
        /// 由StateReactor基类使用，用于订阅游戏状态变化
        /// </summary>
        protected override StateModel<Game.State> Model => _gameState;

        private void Awake()
        {
            _canvas = GetComponent<Canvas>();
        }

        protected override void SetVisibility(bool isVisible)
        {
            _canvas.enabled = isVisible;
        }
    }
}