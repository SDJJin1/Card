using System.Collections.Generic;
using Solitaire.Models;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Solitaire.Services
{
    /// <summary>
    /// 拖放处理服务：管理卡牌拖放操作的完整生命周期，包括开始拖拽、拖拽中、放置和结束拖拽。
    /// 实现IDragAndDropHandler接口，负责计算拖拽偏移、更新卡牌位置和管理拖拽状态。
    /// 确保被拖拽卡牌及其上方所有卡牌作为一个整体移动，并在拖拽失败时恢复原状。
    /// </summary>
    public class DragAndDropHandler : IDragAndDropHandler
    {
        // 常量定义
        private const int DragOrder = 100; // 拖拽期间卡牌的渲染顺序偏移量，确保拖拽的卡牌显示在最上层

        // 组件引用
        private readonly Camera _camera; // 主相机引用，用于屏幕坐标到世界坐标的转换

        // 状态管理
        private IList<Card> _draggedCards; // 当前被拖拽的卡牌列表（从点击卡牌开始及其上方的所有卡牌）

        /// <summary>
        /// 构造函数：初始化拖放处理器，获取主相机引用并创建空列表
        /// 在游戏启动时自动调用，确保相机引用有效
        /// </summary>
        public DragAndDropHandler()
        {
            _camera = Camera.main;
            _draggedCards = new List<Card>();
        }

        /// <summary>
        /// 开始拖拽：初始化拖拽操作，记录被拖拽卡牌的初始位置和偏移量
        /// 计算每张被拖拽卡牌的拖拽原点、偏移量，并设置临时渲染顺序
        /// </summary>
        /// <param name="eventData">指针事件数据，包含拖拽起始位置、输入设备等信息</param>
        /// <param name="draggedCards">被拖拽的卡牌列表，包含从点击卡牌开始及其上方的所有卡牌</param>
        public void BeginDrag(PointerEventData eventData, IList<Card> draggedCards)
        {
            var dragPos = PointerToWorldPoint(eventData); // 将屏幕坐标转换为世界坐标
            _draggedCards = draggedCards;

            for (var i = 0; i < _draggedCards.Count; i++)
            {
                var card = _draggedCards[i];
                card.DragOrigin = card.Position.Value; // 记录拖拽起始位置
                card.DragOffset = card.DragOrigin - dragPos; // 计算卡牌位置与拖拽点的偏移量
                card.OrderToRestore = card.Pile.Cards.IndexOf(card); // 保存原始渲染顺序，用于拖拽结束后恢复
                card.Order.Value = DragOrder + i; // 设置拖拽期间的渲染顺序（确保卡牌显示在最上层）
                card.IsDragged = true; // 标记卡牌为正在拖拽状态
            }
        }

        /// <summary>
        /// 拖拽中：更新被拖拽卡牌的位置，使其跟随指针移动
        /// 每帧或每次指针移动时调用，保持卡牌视觉上跟随用户操作
        /// </summary>
        /// <param name="eventData">指针事件数据，包含当前指针位置、输入设备等信息</param>
        public void Drag(PointerEventData eventData)
        {
            var dragPos = PointerToWorldPoint(eventData);

            for (var i = 0; i < _draggedCards.Count; i++)
            {
                var card = _draggedCards[i];
                card.Position.Value = dragPos + card.DragOffset; // 根据拖拽偏移量更新卡牌位置
            }
        }

        /// <summary>
        /// 放置：标记拖拽结束，卡牌已被成功放置到目标牌堆
        /// 此方法不执行实际放置逻辑，仅更新卡牌的拖拽状态
        /// 实际的放置逻辑由游戏逻辑（如MoveCard命令）处理
        /// </summary>
        public void Drop()
        {
            for (var i = 0; i < _draggedCards.Count; i++)
            {
                var card = _draggedCards[i];
                card.IsDragged = false; // 清除拖拽状态
            }
        }

        /// <summary>
        /// 结束拖拽：当拖拽操作完成但未成功放置时，恢复卡牌的原始位置和渲染顺序
        /// 此方法在拖拽操作结束时调用，无论放置成功与否
        /// 如果卡牌未被成功放置（IsDragged仍为true），则将其恢复至拖拽起始位置
        /// </summary>
        public void EndDrag()
        {
            for (var i = 0; i < _draggedCards.Count; i++)
            {
                var card = _draggedCards[i];

                if (!card.IsDragged)
                    continue; // 如果卡牌已被成功放置，则跳过

                card.IsDragged = false; // 清除拖拽状态
                card.Order.Value = card.OrderToRestore; // 恢复原始渲染顺序
                card.Position.Value = card.DragOrigin; // 恢复原始位置
            }
        }

        /// <summary>
        /// 指针位置转世界坐标：将屏幕上的指针位置转换为世界坐标
        /// 考虑相机Z轴位置，确保转换后的坐标与卡牌处于同一平面
        /// </summary>
        /// <param name="eventData">指针事件数据，包含屏幕坐标</param>
        /// <returns>世界坐标位置</returns>
        private Vector3 PointerToWorldPoint(PointerEventData eventData)
        {
            var screenPoint = new Vector3(
                eventData.position.x,
                eventData.position.y,
                -_camera.transform.position.z // 使用相机Z轴负值，确保世界坐标在相机前方
            );
            return _camera.ScreenToWorldPoint(screenPoint);
        }
    }
}