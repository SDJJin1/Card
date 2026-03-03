using Solitaire.Models;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 匹配弹窗呈现器：显示游戏匹配相关操作（重新开始、新游戏、继续）的弹窗。
    /// 继承自OrientationAwarePresenter，根据屏幕方向调整弹窗和按钮布局。
    /// 负责绑定重新开始、新游戏和继续游戏按钮到对应的游戏命令。
    /// </summary>
    public class PopupMatchPresenter : OrientationAwarePresenter
    {
        // UI按钮序列化字段：在编辑器中分配对应的按钮组件
        [SerializeField]
        private Button _buttonRestart;  // 重新开始按钮（不洗牌）
        [SerializeField]
        private Button _buttonNewMatch; // 新游戏按钮（洗牌后重新开始）
        [SerializeField]
        private Button _buttonContinue; // 继续游戏按钮

        [SerializeField]
        private RectTransform _panelRect; // 弹窗面板的矩形变换组件，用于调整边距

        // Zenject依赖注入：游戏模型，包含重新开始、新游戏和继续游戏的命令
        [Inject]
        private readonly Game _game;

        // 按钮的RectTransform组件引用，用于调整按钮的尺寸和位置
        private RectTransform _rectRestart;
        private RectTransform _rectNewMatch;
        private RectTransform _rectContinue;

        private void Awake()
        {
            _rectRestart = _buttonRestart.GetComponent<RectTransform>();
            _rectNewMatch = _buttonNewMatch.GetComponent<RectTransform>();
            _rectContinue = _buttonContinue.GetComponent<RectTransform>();
        }

        /// <summary>
        /// Start生命周期：调用基类Start并绑定UI按钮到游戏命令
        /// 将重新开始、新游戏和继续游戏按钮分别绑定到游戏的对应命令
        /// 使用AddTo(this)确保订阅在Presenter销毁时自动清理
        /// </summary>
        protected override void Start()
        {
            base.Start();

            // 绑定各个UI按钮到对应的游戏命令
            _game.RestartCommand.BindTo(_buttonRestart).AddTo(this);
            _game.NewMatchCommand.BindTo(_buttonNewMatch).AddTo(this);
            _game.ContinueCommand.BindTo(_buttonContinue).AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：根据横屏/竖屏状态调整弹窗边距和按钮布局
        /// 横屏模式下按钮高度较小，纵向间距更紧凑
        /// 竖屏模式下按钮高度较大，纵向间距更宽松
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        protected override void OnOrientationChanged(bool isLandscape)
        {
            // 调整弹窗面板边距：横屏时左右边距较大，竖屏时上下边距较大
            _panelRect.offsetMin = isLandscape ? new Vector2(250, 200) : new Vector2(150, 250);
            _panelRect.offsetMax = isLandscape ? new Vector2(-250, -200) : new Vector2(-150, -250);

            // 获取重新开始按钮的尺寸作为基准
            var size = _rectRestart.sizeDelta;
            
            // 横屏模式下按钮高度为70，竖屏模式下为140
            size.y = isLandscape ? 70 : 140;
            
            // 重新开始按钮：调整尺寸和位置
            _rectRestart.sizeDelta = size;
            _rectRestart.anchoredPosition = new Vector2(
                _rectRestart.anchoredPosition.x,
                isLandscape ? 60 : 130
            );
            
            // 新游戏按钮：调整尺寸和位置
            _rectNewMatch.sizeDelta = size;
            _rectNewMatch.anchoredPosition = new Vector2(
                _rectNewMatch.anchoredPosition.x,
                isLandscape ? -40 : -40
            );
            
            // 继续游戏按钮：调整尺寸和位置
            _rectContinue.sizeDelta = size;
            _rectContinue.anchoredPosition = new Vector2(
                _rectContinue.anchoredPosition.x,
                isLandscape ? -140 : -210
            );
        }
    }
}
