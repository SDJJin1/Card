using System.Collections.Generic;
using Solitaire.Models;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 排行榜弹窗呈现器：显示游戏高分排行榜，支持横竖屏自适应布局。
    /// 继承自OrientationAwarePresenter，根据屏幕方向调整排行榜条目布局。
    /// 负责绑定关闭按钮、更新排行榜数据和显示空状态提示。
    /// </summary>
    public class PopupLeaderboardPresenter : OrientationAwarePresenter
    {
        // UI组件序列化字段：在编辑器中分配对应的UI元素
        [SerializeField]
        private Button _buttonClose;  // 关闭排行榜弹窗的按钮
        
        [SerializeField]
        private GameObject _labelEmpty; // 空列表提示标签（当排行榜没有数据时显示）
        
        [SerializeField]
        private RectTransform _panelRect; // 排行榜面板的矩形变换组件，用于调整边距
        
        [SerializeField]
        private List<LeaderboardItemPresenter> _itemPresenters; // 排行榜条目呈现器列表，预分配9个条目

        // Zenject依赖注入：排行榜模型，包含排行榜数据和关闭命令
        [Inject]
        private readonly Leaderboard _leaderboard;

        protected override void Start()
        {
            base.Start();

            // 绑定关闭按钮到排行榜的关闭命令
            _leaderboard.CloseCommand.BindTo(_buttonClose).AddTo(this);

            // 监听排行榜条目数量变化，包括初始状态（ObserveCountChanged的true参数）
            _leaderboard
                .Items.ObserveCountChanged(true)
                .Subscribe(count =>
                {
                    // 遍历所有预分配的条目呈现器
                    for (var i = 0; i < _itemPresenters.Count; i++)
                    {
                        // 如果索引小于当前排行榜条目数，获取对应条目数据；否则设为null
                        var item = i < _leaderboard.Items.Count ? _leaderboard.Items[i] : null;
                        var itemPresenter = _itemPresenters[i];
                        
                        // 初始化条目呈现器，null数据会使呈现器隐藏
                        itemPresenter.Initialize(item, i);
                    }

                    // 当排行榜为空时显示空状态提示标签，否则隐藏
                    _labelEmpty.SetActive(count == 0);
                })
                .AddTo(this);
        }

        /// <summary>
        /// 屏幕方向变化回调：根据横屏/竖屏状态调整排行榜面板边距和条目布局
        /// 横屏模式：3x3网格布局（9个条目按3行3列排列）
        /// 竖屏模式：垂直列表布局（9个条目垂直排列）
        /// </summary>
        /// <param name="isLandscape">是否为横屏模式</param>
        protected override void OnOrientationChanged(bool isLandscape)
        {
            // 调整面板边距：横屏时左右边距较大，竖屏时上下边距较大
            _panelRect.offsetMin = isLandscape ? new Vector2(250, 200) : new Vector2(150, 250);
            _panelRect.offsetMax = isLandscape ? new Vector2(-250, -200) : new Vector2(-150, -250);

            // 遍历所有条目呈现器，根据屏幕方向重新布局
            for (var i = 0; i < _itemPresenters.Count; i++)
            {
                var itemPresenter = _itemPresenters[i];
                var size = itemPresenter.GetSize(); // 获取条目的尺寸

                if (isLandscape)
                {
                    // 横屏模式：3x3网格布局
                    // 第0-2个条目：左列（X坐标为-size.x）
                    // 第3-5个条目：中列（X坐标为0）
                    // 第6-8个条目：右列（X坐标为size.x）
                    // Y坐标计算：size.y - i % 3 * size.y，形成从上到下的排列
                    itemPresenter.UpdatePosition(
                        new Vector2(
                            i < 3
                                ? -size.x
                                : i > 5
                                    ? size.x
                                    : 0,
                            size.y - i % 3 * size.y
                        )
                    );
                }
                else
                {
                    // 竖屏模式：9个条目垂直排列，从中间向两边展开
                    // (4 - i) * size.y 使条目按索引顺序垂直排列，索引0在顶部
                    itemPresenter.UpdatePosition(new Vector2(0f, (4 - i) * size.y));
                }
            }
        }
    }
}
