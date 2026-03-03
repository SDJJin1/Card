using Solitaire.Models;
using TMPro;
using UnityEngine;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 排行榜条目呈现器：管理单个排行榜条目的UI显示和布局。
    /// 负责初始化条目内容、更新位置以及控制可见性。
    /// 通常由LeaderboardPresenter动态实例化和配置。
    /// </summary>
    public class LeaderboardItemPresenter : MonoBehaviour
    {
        /// <summary>
        /// 文本标签：用于显示排行榜条目的序号、分数和日期
        /// 格式示例：#1 <color=#00FF80>100</color> - 14:30 12/25/2023
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI _label;

        // 矩形变换组件，用于控制条目的位置和大小
        private RectTransform _rect;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
        }

        /// <summary>
        /// 初始化排行榜条目：根据提供的数据和序号设置文本内容
        /// 如果条目为空，则隐藏此呈现器
        /// </summary>
        /// <param name="item">排行榜条目数据，包含分数和日期</param>
        /// <param name="index">条目在排行榜中的序号（从0开始）</param>
        public void Initialize(Leaderboard.Item item, int index)
        {
            if (item == null)
            {
                // 如果条目为空，则隐藏此呈现器
                SetVisiblity(false);
                return;
            }

            // 设置文本：序号、分数（绿色显示）和日期
            _label.text = $"#{index + 1} <color=#00FF80>{item.Points}</color> - {item.Date}";
            SetVisiblity(true);
        }

        /// <summary>
        /// 更新条目位置：设置RectTransform的锚点位置
        /// 通常由父级容器调用，用于布局管理
        /// </summary>
        /// <param name="position">目标位置（相对于锚点的坐标）</param>
        public void UpdatePosition(Vector2 position)
        {
            _rect.anchoredPosition = position;
        }

        /// <summary>
        /// 获取条目尺寸：返回RectTransform的大小
        /// 用于父级容器计算布局和间距
        /// </summary>
        /// <returns>条目的尺寸（Vector2）</returns>
        public Vector2 GetSize()
        {
            return _rect.sizeDelta;
        }

        /// <summary>
        /// 设置可见性：根据参数激活或禁用游戏对象
        /// 优化性能：只在状态确实发生变化时才修改gameObject.activeSelf
        /// </summary>
        /// <param name="isVisible">是否可见</param>
        private void SetVisiblity(bool isVisible)
        {
            if ((!gameObject.activeSelf && isVisible) || (gameObject.activeSelf && !isVisible))
                gameObject.SetActive(isVisible);
        }
    }
}
