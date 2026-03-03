using Solitaire.Helpers;

namespace Solitaire.Models
{
    /// <summary>
    /// 游戏状态管理器：管理当前游戏的运行状态。
    /// 继承自StateModel<Game.State>，使用响应式属性State来跟踪和通知状态变化。
    /// 游戏状态包括：Home（主界面）、Dealing（发牌中）、Playing（游戏中）、Paused（暂停）、Win（胜利）。
    /// </summary>
    public class GameState : StateModel<Game.State>
    {
        /// <summary>
        /// 构造函数：使用初始状态Game.State.Home初始化游戏状态
        /// 游戏启动时默认处于主界面状态
        /// </summary>
        public GameState()
            : base(Game.State.Home) { }
    }
}
