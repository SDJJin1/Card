using Solitaire.Models;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 选项弹窗呈现器：显示游戏选项设置（抽牌模式、音频开关）的弹窗。
    /// 继承自OrientationAwarePresenter，根据屏幕方向调整弹窗边距。
    /// 负责绑定关闭按钮、选项切换开关，并显示需要重启游戏的提示。
    /// </summary>
    public class PopupOptionsPresenter : OrientationAwarePresenter
    {
        // UI组件序列化字段：在编辑器中分配对应的UI元素
        [SerializeField]
        private Button _buttonClose;  // 关闭选项弹窗的按钮
        
        [SerializeField]
        private Toggle _toggleDraw;   // 抽三张牌/抽一张牌的切换开关
        
        [SerializeField]
        private Toggle _toggleAudio;  // 音频开关的切换开关
        
        [SerializeField]
        private TextMeshProUGUI _labelRestart; // 需要重启游戏的提示标签
        
        [SerializeField]
        private RectTransform _panelRect; // 弹窗面板的矩形变换组件，用于调整边距

        // Zenject依赖注入：选项模型，包含选项状态和命令
        [Inject]
        private readonly Options _options;

        /// <summary>
        /// Start生命周期：调用基类Start并初始化选项数据绑定
        /// 绑定关闭按钮到选项的关闭命令
        /// 绑定Toggle开关到选项的响应式属性
        /// 订阅RestartNeeded属性变化，控制重启提示的显示/隐藏
        /// </summary>
        protected override void Start()
        {
            base.Start();

            // 绑定关闭按钮到选项的关闭命令
            _options.CloseCommand.BindTo(_buttonClose).AddTo(this);
            
            // 将抽三张牌选项与Toggle进行双向绑定
            _options.DrawThree.BindTo(_toggleDraw).AddTo(this);
            
            // 将音频开关选项与Toggle进行双向绑定
            _options.AudioEnabled.BindTo(_toggleAudio).AddTo(this);
            
            // 监听是否需要重启游戏的提示，根据RestartNeeded值显示或隐藏提示标签
            _options
                .RestartNeeded.Subscribe(restartNeeded =>
                    _labelRestart.gameObject.SetActive(restartNeeded)
                )
                .AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：根据横屏/竖屏状态调整弹窗面板边距
        /// 横屏模式下左右边距更大，竖屏模式下上下边距更大
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        protected override void OnOrientationChanged(bool isLandscape)
        {
            _panelRect.offsetMin = isLandscape ? new Vector2(250, 200) : new Vector2(150, 250);
            _panelRect.offsetMax = isLandscape ? new Vector2(-250, -200) : new Vector2(-150, -250);
        }
    }
}
