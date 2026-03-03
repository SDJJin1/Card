using Solitaire.Helpers;
using Solitaire.Services;
using UniRx;

namespace Solitaire.Models
{
    /// <summary>
    /// 游戏选项管理器：管理用户可配置的游戏选项，如抽牌模式、音频开关等。
    /// 继承自DisposableEntity，自动管理响应式属性和订阅的生命周期。
    /// 处理选项变更逻辑，包括选项变更时可能需要重启游戏的检测，以及音频控制的联动。
    /// </summary>
    public class Options : DisposableEntity
    {
        // 依赖注入：游戏实例，用于执行重启等操作
        private readonly Game _game;
        
        // 依赖注入：游戏弹窗状态，用于控制选项弹窗的显示和隐藏
        private readonly GamePopup _gamePopup;
        
        // 依赖注入：游戏状态，用于判断当前游戏阶段
        private readonly GameState _gameState;

        /// <summary>
        /// 构造函数：初始化选项管理器，设置响应式属性和命令
        /// </summary>
        /// <param name="game">游戏实例</param>
        /// <param name="gameState">游戏状态实例</param>
        /// <param name="gamePopup">游戏弹窗状态实例</param>
        /// <param name="audioService">音频服务实例，用于控制背景音乐和音效</param>
        public Options(
            Game game,
            GameState gameState,
            GamePopup gamePopup,
            IAudioService audioService
        )
        {
            _game = game;
            _gameState = gameState;
            _gamePopup = gamePopup;

            // 关闭命令：仅在选项弹窗打开时可用
            CloseCommand = new ReactiveCommand(
                gamePopup.State.Select(s => s == Game.Popup.Options)
            );
            CloseCommand.Subscribe(_ => Close()).AddTo(this);

            // 检测抽三张牌选项的变更：如果游戏已经开始，则标记需要重启
            DrawThree
                .Where(_ => _game.HasStarted.Value)
                .Subscribe(_ => RestartNeeded.Value = true)
                .AddTo(this);

            // 音频开关控制：根据AudioEnabled属性的值控制音频服务的音量
            AudioEnabled
                .Subscribe(audioEnabled =>
                {
                    // 设置音频服务的音量（启用时为1，禁用时为0）
                    audioService.SetVolume(audioEnabled ? 1f : 0f);

                    // 如果启用音频，则播放背景音乐；否则停止背景音乐
                    if (audioEnabled)
                        audioService.PlayMusic(Audio.Music, 0.3333f);
                    else
                        audioService.StopMusic();
                })
                .AddTo(this);
        }

        // 响应式属性
        public BoolReactiveProperty DrawThree { get; } = new(false);      // 是否抽三张牌（默认为单张）
        public BoolReactiveProperty AudioEnabled { get; } = new(true);    // 音频是否启用（默认启用）
        public BoolReactiveProperty RestartNeeded { get; } = new(false);  // 是否需要重启游戏（选项变更后）
        public ReactiveCommand CloseCommand { get; }                      // 关闭选项弹窗的命令

        /// <summary>
        /// 关闭选项弹窗：根据是否需要重启和当前游戏状态，执行不同的关闭逻辑
        /// </summary>
        private void Close()
        {
            if (RestartNeeded.Value)
            {
                // 如果需要重启，则根据当前游戏状态执行重启
                if (_gameState.State.Value == Game.State.Paused)
                {
                    // 如果游戏处于暂停状态，则执行重启命令
                    _game.RestartCommand.Execute();
                }
                else
                {
                    // 否则，标记游戏未开始，并关闭弹窗
                    _game.HasStarted.Value = false;
                    _gamePopup.State.Value = Game.Popup.None;
                }

                // 重置重启标记
                RestartNeeded.Value = false;
            }
            else
            {
                // 如果不需要重启，则根据当前游戏状态继续游戏或仅关闭弹窗
                if (_gameState.State.Value == Game.State.Paused)
                    _game.ContinueCommand.Execute();
                else
                    _gamePopup.State.Value = Game.Popup.None;
            }
        }
    }
}
