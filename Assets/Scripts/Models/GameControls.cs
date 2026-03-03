using Cysharp.Threading.Tasks;
using Solitaire.Helpers;
using Solitaire.Services;
using UniRx;

namespace Solitaire.Models
{
    /// <summary>
    /// 游戏控制管理器：管理游戏中的UI命令和按钮交互。
    /// 继承自DisposableEntity，自动管理响应式命令的生命周期。
    /// 负责创建和配置主页、撤销、提示等游戏控制命令。
    /// </summary>
    public class GameControls : DisposableEntity
    {
        /// <summary>
        /// 构造函数：初始化游戏控制命令及其可用性条件
        /// </summary>
        /// <param name="game">游戏实例，用于执行提示等操作</param>
        /// <param name="gameState">游戏状态，用于判断当前游戏阶段</param>
        /// <param name="commandService">命令服务，用于执行撤销操作</param>
        /// <param name="movesService">移动计数服务，用于记录撤销操作</param>
        public GameControls(
            Game game,
            GameState gameState,
            ICommandService commandService,
            IMovesService movesService
        )
        {
            // 创建可观察对象：判断游戏是否处于"进行中"状态
            var isPlayingSource = gameState.State.Select(s => s == Game.State.Playing);

            // 主页命令：在游戏进行中或胜利状态下可用，点击后返回主界面
            HomeCommand = new ReactiveCommand(
                gameState.State.Select(s => s == Game.State.Playing || s == Game.State.Win)
            );
            
            HomeCommand.Subscribe(_ => gameState.State.Value = Game.State.Home).AddTo(this);

            // 撤销命令：在游戏进行中且命令服务允许撤销时可用
            // CombineLatest将两个可观察对象的最新值组合，确保两个条件同时满足
            UndoCommand = new ReactiveCommand(
                isPlayingSource.CombineLatest(
                    commandService.CanUndo,
                    (isPlaying, canUndo) => isPlaying && canUndo
                )
            );
            
            UndoCommand
                .Subscribe(_ =>
                {
                    commandService.Undo();   // 执行撤销操作
                    movesService.Increment(); // 记录移动次数（撤销也算一次移动）
                })
                .AddTo(this);

            // 提示命令：在游戏进行中可用，使用异步响应式命令以支持异步提示操作
            HintCommand = new AsyncReactiveCommand(isPlayingSource);
            
            HintCommand
                .Subscribe(_ => game.TryShowHintAsync().ToObservable().AsUnitObservable())
                .AddTo(this);
        }

        // 公共属性：游戏控制命令，可在UI中绑定到按钮
        public ReactiveCommand HomeCommand { get; }   // 返回主页命令
        public ReactiveCommand UndoCommand { get; }   // 撤销命令
        public AsyncReactiveCommand HintCommand { get; } // 提示命令（异步）
    }
}
