using Solitaire.Services;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 游戏信息呈现器：显示游戏得分、移动次数等信息，并根据屏幕方向调整布局。
    /// 继承自OrientationAwarePresenter，实现屏幕方向变化时的自适应布局。
    /// 使用UniRx将服务中的数据绑定到UI文本，实现响应式更新。
    /// </summary>
    public class GameInfoPresenter : OrientationAwarePresenter
    {
        // UI组件序列化字段：在编辑器中分配对应的UI元素
        [SerializeField] private TextMeshProUGUI _labelPoints; // 得分文本标签
        [SerializeField] private TextMeshProUGUI _labelMoves;  // 移动次数文本标签
        
        [SerializeField] private RectTransform _rectPoints; // 得分UI的矩形变换组件
        [SerializeField] private RectTransform _rectTime;   // 时间UI的矩形变换组件（当前未使用）
        [SerializeField] private RectTransform _rectMoves;  // 移动次数UI的矩形变换组件

        // Zenject依赖注入：分数服务和移动次数服务
        [Inject] private readonly IPointsService _pointsService;
        [Inject] private readonly IMovesService _movesService;

        protected override void Start()
        {
            base.Start();

            // 将分数服务中的分数值绑定到得分文本标签
            _pointsService.Points.SubscribeToText(_labelPoints).AddTo(this);
            // 将移动次数服务中的移动次数绑定到移动次数文本标签
            _movesService.Moves.SubscribeToText(_labelMoves).AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：根据横屏/竖屏状态调整信息UI的布局
        /// 横屏模式下各元素分布在屏幕四个角，竖屏模式下分布在顶部左右两侧
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        protected override void OnOrientationChanged(bool isLandscape)
        {
            // 调整得分UI的位置：横屏时距离左上角50像素，竖屏时紧贴左上角
            _rectPoints.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, isLandscape ? 50 : 0,
                _rectPoints.sizeDelta.x);
            _rectPoints.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, isLandscape ? 50 : 0,
                _rectPoints.sizeDelta.y);

            // 调整移动次数UI的位置和锚点：
            // 横屏时位于左下角，竖屏时位于右上角
            _rectMoves.anchorMin = isLandscape ? Vector2.zero : Vector2.one;
            _rectMoves.anchorMax = isLandscape ? Vector2.zero : Vector2.one;
            _rectMoves.pivot = isLandscape ? Vector2.zero : Vector2.one;
            _rectMoves.SetInsetAndSizeFromParentEdge(isLandscape ? RectTransform.Edge.Left : RectTransform.Edge.Right,
                isLandscape ? 50 : 0, _rectMoves.sizeDelta.x);
            _rectMoves.SetInsetAndSizeFromParentEdge(isLandscape ? RectTransform.Edge.Bottom : RectTransform.Edge.Top,
                isLandscape ? 120 : 0, _rectMoves.sizeDelta.y);
        }
    }
}