using DG.Tweening;
using Solitaire.Models;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 主界面呈现器：管理游戏主界面的UI元素、动画和布局。
    /// 继承自OrientationAwarePresenter，根据屏幕方向调整布局和动画。
    /// 负责绑定主界面按钮命令，并播放进入主界面时的动画序列。
    /// </summary>
    public class HomePresenter : OrientationAwarePresenter
    {
        // UI按钮序列化字段：在编辑器中分配对应的按钮组件
        [SerializeField]
        private Button _buttonNewMatch;    // 新游戏按钮
        [SerializeField]
        private Button _buttonContinue;    // 继续游戏按钮
        [SerializeField]
        private Button _buttonOptions;     // 选项按钮
        [SerializeField]
        private Button _buttonLeaderboard; // 排行榜按钮

        // UI布局元素序列化字段：在编辑器中分配对应的RectTransform组件
        [SerializeField]
        private RectTransform _rectCards;         // 卡牌动画容器
        [SerializeField]
        private RectTransform _rectSuitsCenter;   // 竖屏时花色图标的中心容器
        [SerializeField]
        private RectTransform _rectSuitsLeft;     // 横屏时花色图标的左侧容器
        [SerializeField]
        private RectTransform _rectSuitsRight;    // 横屏时花色图标的右侧容器

        // Zenject依赖注入：游戏模型、弹窗状态和游戏状态
        [Inject]
        private readonly Game _game;
        [Inject]
        private readonly GamePopup _gamePopup;
        [Inject]
        private readonly GameState _gameState;

        // 按钮的RectTransform组件引用，用于调整布局位置
        private RectTransform _rectOptions;
        private RectTransform _rectLeaderboard;

        // DOTween动画序列，用于卡牌和花色图标的动画
        private Sequence _sequenceCards;          // 卡牌旋转动画序列
        private Sequence _sequenceSuitsCenter;    // 竖屏花色动画序列
        private Sequence _sequenceSuitsLeft;      // 横屏左侧花色动画序列
        private Sequence _sequenceSuitsRight;     // 横屏右侧花色动画序列

        private void Awake()
        {
            _rectOptions = _buttonOptions.GetComponent<RectTransform>();
            _rectLeaderboard = _buttonLeaderboard.GetComponent<RectTransform>();
        }

        protected override void Start()
        {
            base.Start();

            // 将各个UI按钮与对应的游戏命令进行绑定
            _game.NewMatchCommand.BindTo(_buttonNewMatch).AddTo(this);
            _game.ContinueCommand.BindTo(_buttonContinue).AddTo(this);
            _gamePopup.OptionsCommand.BindTo(_buttonOptions).AddTo(this);
            _gamePopup.LeaderboardCommand.BindTo(_buttonLeaderboard).AddTo(this);

            // 监听游戏状态变化：当进入主界面时播放动画序列
            _gameState
                .State.Where(state => state == Game.State.Home)
                .Subscribe(_ =>
                    PlayAnimationSequence(_orientation.State.Value == Orientation.Landscape)
                )
                .AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：根据横屏/竖屏状态调整UI布局并播放相应动画
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        protected override void OnOrientationChanged(bool isLandscape)
        {
            // 调整卡牌动画容器的位置：横屏时下移120像素，竖屏时在默认位置
            _rectCards.anchoredPosition = isLandscape ? new Vector2(0, -120) : Vector2.zero;

            // 根据屏幕方向调整选项和排行榜按钮的位置
            if (isLandscape)
            {
                // 横屏模式：选项按钮靠左，排行榜按钮靠右
                _rectOptions.SetInsetAndSizeFromParentEdge(
                    RectTransform.Edge.Left,
                    50,
                    _rectOptions.sizeDelta.x
                );
                _rectLeaderboard.SetInsetAndSizeFromParentEdge(
                    RectTransform.Edge.Right,
                    50,
                    _rectLeaderboard.sizeDelta.x
                );
            }
            else
            {
                // 竖屏模式：选项和排行榜按钮位于底部中心，左右对称分布
                _rectOptions.anchorMin = new Vector2(0.5f, 0f);
                _rectOptions.anchorMax = new Vector2(0.5f, 0f);
                _rectOptions.anchoredPosition = new Vector2(-70f, _rectOptions.sizeDelta.y);

                _rectLeaderboard.anchorMin = new Vector2(0.5f, 0f);
                _rectLeaderboard.anchorMax = new Vector2(0.5f, 0f);
                _rectLeaderboard.anchoredPosition = new Vector2(70f, _rectLeaderboard.sizeDelta.y);
            }

            // 根据屏幕方向播放相应的动画序列
            PlayAnimationSequence(isLandscape);
        }

        /// <summary>
        /// 播放动画序列：根据屏幕方向播放卡牌和花色图标的动画
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        private void PlayAnimationSequence(bool isLandscape)
        {
            // 播放卡牌旋转动画
            AnimateCards(ref _sequenceCards);

            if (isLandscape)
            {
                // 横屏模式：分别播放左侧和右侧的花色图标动画
                AnimateSuits(ref _sequenceSuitsLeft, _rectSuitsLeft, false);
                AnimateSuits(ref _sequenceSuitsRight, _rectSuitsRight, true);
            }
            else
            {
                // 竖屏模式：播放中心的花色图标动画
                AnimateSuits(ref _sequenceSuitsCenter, _rectSuitsCenter, false);
            }
        }

        /// <summary>
        /// 播放卡牌旋转动画：创建或重启卡牌旋转动画序列
        /// 每张卡牌依次旋转不同的角度，形成扇形展开效果
        /// </summary>
        /// <param name="sequence">卡牌动画序列的引用</param>
        private void AnimateCards(ref Sequence sequence)
        {
            if (sequence == null)
            {
                // 首次创建动画序列
                sequence = DOTween.Sequence();
                sequence.SetAutoKill(false); // 不自动销毁，以便重复使用

                // 为每张卡牌创建旋转动画
                for (var i = 1; i < _rectCards.childCount; i++)
                {
                    var rect = _rectCards.GetChild(i);
                    rect.localEulerAngles = new Vector3(0f, 0f, 37.5f);

                    // 创建旋转动画：每张卡牌以不同速度旋转到不同角度
                    Tweener tween = rect.DOLocalRotate(
                            new Vector3(0f, 0f, -i * 25f),
                            i * 0.3333f,
                            RotateMode.LocalAxisAdd
                        )
                        .SetEase(Ease.Linear);

                    sequence.Insert(0, tween);
                }
            }
            else
            {
                // 重启现有动画序列
                sequence.Restart();
            }
        }

        /// <summary>
        /// 播放花色图标动画：创建或重启花色图标的缩放和弹跳动画
        /// 每个花色图标依次出现并弹跳，形成序列动画效果
        /// </summary>
        /// <param name="sequence">花色动画序列的引用</param>
        /// <param name="rectSuits">花色图标容器的RectTransform</param>
        /// <param name="isReverse">是否反向播放（从最后一个到第一个）</param>
        private void AnimateSuits(ref Sequence sequence, RectTransform rectSuits, bool isReverse)
        {
            if (sequence == null)
            {
                // 首次创建动画序列
                sequence = DOTween.Sequence();
                sequence.SetAutoKill(false); // 不自动销毁，以便重复使用
                sequence.AppendInterval(1f); // 开始前等待1秒

                // 根据isReverse参数决定遍历方向
                for (
                    var i = isReverse ? rectSuits.childCount - 1 : 0;
                    isReverse ? i >= 0 : i < rectSuits.childCount;
                    i += isReverse ? -1 : 1
                )
                {
                    var rect = rectSuits.GetChild(i);
                    rect.transform.localScale = Vector3.zero;

                    // 为每个花色图标添加缩放和弹跳动画
                    sequence
                        .Append(rect.DOScale(Vector3.one, 0.125f).SetEase(Ease.InCubic))      // 快速放大
                        .Append(rect.DOPunchScale(Vector3.one * 0.5f, 0.125f).SetEase(Ease.OutCubic)); // 弹跳效果
                }
            }
            else
            {
                // 重启现有动画序列
                sequence.Restart();
            }
        }
    }
}
