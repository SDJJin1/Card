using Solitaire.Models;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 游戏控制界面呈现器：管理游戏控制按钮的UI呈现和交互绑定。
    /// 继承自OrientationAwarePresenter，根据屏幕方向自动调整按钮布局。
    /// 负责将UI按钮与游戏命令进行绑定，实现界面与游戏逻辑的解耦。
    /// </summary>
    public class GameControlsPresenter : OrientationAwarePresenter
    {
        // UI按钮序列化字段：在编辑器中分配对应的按钮组件
        [SerializeField] private Button _buttonOptions;    // 选项按钮
        [SerializeField] private Button _buttonHome;       // 主页按钮
        [SerializeField] private Button _buttonMatch;      // 匹配按钮
        [SerializeField] private Button _buttonUndo;       // 撤销按钮
        [SerializeField] private Button _buttonHint;       // 提示按钮
        [SerializeField] private Button _buttonLeaderboard;// 排行榜按钮

        // Zenject依赖注入：游戏控制命令和弹窗状态
        [Inject] private readonly GameControls _gameControls;
        [Inject] private readonly GamePopup _gamePopup;
        
        // 按钮的RectTransform组件引用，用于调整布局位置
        private RectTransform _rectOptions;
        private RectTransform _rectHome;
        private RectTransform _rectMatch;
        private RectTransform _rectUndo;
        private RectTransform _rectHint;
        private RectTransform _rectLeaderboard;

        private void Awake()
        {
            _rectOptions = _buttonOptions.GetComponent<RectTransform>();
            _rectHome = _buttonHome.GetComponent<RectTransform>();
            _rectMatch = _buttonMatch.GetComponent<RectTransform>();
            _rectUndo = _buttonUndo.GetComponent<RectTransform>();
            _rectHint = _buttonHint.GetComponent<RectTransform>();
            _rectLeaderboard = _buttonLeaderboard.GetComponent<RectTransform>();
        }

        protected override void Start()
        {
            base.Start();

            // 将各个UI按钮与对应的游戏命令进行绑定
            _gamePopup.OptionsCommand.BindTo(_buttonOptions).AddTo(this);
            _gameControls.HomeCommand.BindTo(_buttonHome).AddTo(this);
            _gamePopup.MatchCommand.BindTo(_buttonMatch).AddTo(this);
            _gameControls.UndoCommand.BindTo(_buttonUndo).AddTo(this);
            _gameControls.HintCommand.BindTo(_buttonHint).AddTo(this);
            _gamePopup.LeaderboardCommand.BindTo(_buttonLeaderboard).AddTo(this);
        }

        protected override void OnOrientationChanged(bool isLandscape)
        {
            // 根据横竖屏设置不同的X轴位置，Y轴位置保持不变
            _rectOptions.anchoredPosition = new Vector2(isLandscape ? -350 : -275, _rectOptions.anchoredPosition.y);
            _rectHome.anchoredPosition = new Vector2(isLandscape ? -210 : -165, _rectHome.anchoredPosition.y);
            _rectMatch.anchoredPosition = new Vector2(isLandscape ? -70 : -55, _rectMatch.anchoredPosition.y);
            _rectUndo.anchoredPosition = new Vector2(isLandscape ? 70 : 55, _rectUndo.anchoredPosition.y);
            _rectHint.anchoredPosition = new Vector2(isLandscape ? 210 : 165, _rectHint.anchoredPosition.y);
            _rectLeaderboard.anchoredPosition =
                new Vector2(isLandscape ? 350 : 275, _rectLeaderboard.anchoredPosition.y);
        }
    }
}