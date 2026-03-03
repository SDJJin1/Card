using Solitaire.Helpers;
using UniRx;

namespace Solitaire.Models
{
    /// <summary>
    /// 游戏弹窗管理器：管理游戏中的弹窗状态和弹窗打开命令。
    /// 继承自StateModel<Game.Popup>，提供弹窗状态的响应式管理。
    /// 负责处理选项、排行榜和匹配弹窗的打开逻辑，并根据游戏状态调整弹窗可用性。
    /// </summary>
    public class GamePopup : StateModel<Game.Popup>
    {
        /// <summary>
        /// 构造函数：初始化弹窗状态并配置各个弹窗打开命令
        /// </summary>
        /// <param name="gameState">游戏状态实例，用于判断当前游戏阶段</param>
        public GamePopup(GameState gameState)
            : base(Game.Popup.None)
        {
            // 选项弹窗命令：在主界面或游戏进行中时可用
            OptionsCommand = new ReactiveCommand(
                gameState.State.Select(s => s == Game.State.Home || s == Game.State.Playing)
            );

            OptionsCommand
                .Subscribe(_ =>
                {
                    // 如果当前在游戏中，则先暂停游戏
                    if (gameState.State.Value == Game.State.Playing)
                        gameState.State.Value = Game.State.Paused;

                    // 打开选项弹窗
                    State.Value = Game.Popup.Options;
                })
                .AddTo(this);

            // 排行榜弹窗命令：在主界面或游戏进行中时可用
            LeaderboardCommand = new ReactiveCommand(
                gameState.State.Select(s => s == Game.State.Home || s == Game.State.Playing)
            );

            LeaderboardCommand
                .Subscribe(_ =>
                {
                    // 如果当前在游戏中，则先暂停游戏
                    if (gameState.State.Value == Game.State.Playing)
                        gameState.State.Value = Game.State.Paused;

                    // 打开排行榜弹窗
                    State.Value = Game.Popup.Leaderboard;
                })
                .AddTo(this);

            // 匹配弹窗命令：仅在游戏进行中时可用
            MatchCommand = new ReactiveCommand(
                gameState.State.Select(s => s == Game.State.Playing)
            );

            MatchCommand
                .Subscribe(_ =>
                {
                    // 暂停游戏并打开匹配弹窗
                    gameState.State.Value = Game.State.Paused;
                    State.Value = Game.Popup.Match;
                })
                .AddTo(this);
        }

        // 公共属性：弹窗打开命令，可在UI中绑定到按钮
        public ReactiveCommand OptionsCommand { get; }    // 选项弹窗命令
        public ReactiveCommand LeaderboardCommand { get; } // 排行榜弹窗命令
        public ReactiveCommand MatchCommand { get; }      // 匹配弹窗命令
    }
}
