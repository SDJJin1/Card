using System.Linq;
using Solitaire.Models;
using Solitaire.Services;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 游戏主呈现器：管理游戏的整体生命周期、相机设置和游戏状态切换。
    /// 负责初始化游戏模型与视图的绑定，根据游戏状态控制UI交互和音乐播放。
    /// </summary>
    public class GamePresenter : MonoBehaviour
    {
        // 相机尺寸常量：根据屏幕方向设置不同的正交相机大小
        private const float CamSizeLandscape = 4.25f;  // 横屏模式下的相机正交大小
        private const float CamSizePortrait = 8.25f;   // 竖屏模式下的相机正交大小

        // UI组件序列化字段：在编辑器中分配对应的组件
        [SerializeField]
        private Physics2DRaycaster _cardRaycaster; // 2D物理射线投射器，用于卡牌交互检测

        [SerializeField]
        private PilePresenter _pileStock;          // 发牌堆呈现器

        [SerializeField]
        private PilePresenter _pileWaste;          // 弃牌堆呈现器

        [SerializeField]
        private PilePresenter[] _pileFoundations;  // 基础牌堆呈现器数组（4个）

        [SerializeField]
        private PilePresenter[] _pileTableaus;     // 桌面牌堆呈现器数组（7个）

        // Zenject依赖注入
        [Inject]
        private readonly IAudioService _audioService; // 音频服务，用于播放背景音乐

        [Inject]
        private readonly Game _game;                  // 游戏逻辑控制器

        [Inject]
        private readonly GameState _gameState;        // 游戏状态管理器

        [Inject]
        private readonly OrientationState _orientation; // 屏幕方向状态管理器

        // 私有字段
        private Camera _camera;                      // 主相机引用
        private int _layerInteractable;              // 可交互图层的索引

        /// <summary>
        /// Awake生命周期：初始化组件引用和图层设置
        /// 在Start之前执行，确保游戏初始化前准备好所有引用
        /// </summary>
        private void Awake()
        {
            _camera = Camera.main;  // 获取场景主相机
            _layerInteractable = LayerMask.NameToLayer("Interactable"); // 获取可交互图层的索引
        }
        
        /// <summary>
        /// Start生命周期：初始化游戏状态订阅、游戏逻辑和相机设置
        /// 使用AddTo(this)确保订阅在组件销毁时自动取消
        /// </summary>
        private void Start()
        {
            // 订阅屏幕方向变化，调整相机正交大小
            _orientation.State.Subscribe(AdjustCamera).AddTo(this);

            // 订阅游戏状态变化，处理状态切换时的逻辑
            _gameState.State.Pairwise().Subscribe(HandleGameStateChanges).AddTo(this);

            // 初始化游戏：将视图中的牌堆绑定到游戏模型
            _game.Init(
                _pileStock.Pile,
                _pileWaste.Pile,
                _pileFoundations.Select(p => p.Pile).ToList(),
                _pileTableaus.Select(p => p.Pile).ToList()
            );

            // 初始设置为剔除游戏元素层（仅显示主界面）
            SetCameraLayers(true);
        }

        /// <summary>
        /// Update生命周期：每帧检测胜利条件
        /// 只在游戏进行中状态检测，避免不必要的计算
        /// </summary>
        private void Update()
        {
            // 仅在游戏进行中状态检测胜利条件
            if (_gameState.State.Value == Game.State.Playing)
                _game.DetectWinCondition();
        }

        /// <summary>
        /// 调整相机设置：根据屏幕方向设置相机的正交大小
        /// 横屏模式使用较小的相机尺寸，竖屏模式使用较大的相机尺寸
        /// </summary>
        /// <param name="orientation">当前屏幕方向</param>
        private void AdjustCamera(Orientation orientation)
        {
            _camera.orthographicSize =
                orientation == Orientation.Landscape ? CamSizeLandscape : CamSizePortrait;
        }

        /// <summary>
        /// 处理游戏状态变化：根据状态切换执行相应操作
        /// 使用Pairwise获取前后状态，可以精确判断状态转换
        /// </summary>
        /// <param name="state">包含前后状态的Pair对象</param>
        private void HandleGameStateChanges(Pair<Game.State> state)
        {
            // 从主界面进入游戏时的处理
            if (state.Previous == Game.State.Home)
            {
                // 渲染所有游戏元素并播放背景音乐
                SetCameraLayers(false);
                _audioService.PlayMusic(Audio.Music, 0.3333f);
            }
            // 从游戏返回主界面时的处理
            else if (state.Current == Game.State.Home)
            {
                // 剔除游戏元素层并停止背景音乐
                SetCameraLayers(true);
                _audioService.StopMusic();
            }

            // 仅在游戏进行中状态启用卡牌交互检测
            _cardRaycaster.enabled = state.Current == Game.State.Playing;
        }

        /// <summary>
        /// 设置相机渲染层：控制游戏元素的显示和隐藏
        /// 通过修改相机的剔除掩码实现图层控制
        /// </summary>
        /// <param name="cullGame">
        /// true：剔除游戏元素层（仅显示主界面）
        /// false：渲染所有层（显示完整游戏界面）
        /// </param>
        private void SetCameraLayers(bool cullGame)
        {
            if (cullGame)
                // 渲染除Interactable层之外的所有层（隐藏游戏元素）
                _camera.cullingMask = ~(1 << _layerInteractable);
            else
                // 渲染所有层（显示完整游戏界面）
                _camera.cullingMask = ~0;
        }
    }
}
