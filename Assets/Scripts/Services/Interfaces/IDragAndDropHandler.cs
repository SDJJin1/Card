using System.Collections.Generic;
using Solitaire.Models;
using UnityEngine.EventSystems;

namespace Solitaire.Services
{
    /// <summary>
    /// 拖放处理接口：定义卡牌拖放操作的完整生命周期管理。
    /// 此接口为拖放系统提供抽象层，负责处理卡牌的拖拽开始、拖拽中、放置和拖拽结束的完整流程。
    /// 具体的拖放处理实现应注入到此接口，以实现游戏逻辑与拖放交互的解耦。
    /// </summary>
    public interface IDragAndDropHandler
    {
        /// <summary>
        /// 开始拖拽：初始化拖拽操作，记录拖拽的卡牌集合和初始位置。
        /// 通常在卡牌被点击并开始拖拽时调用，准备后续的拖拽更新和放置逻辑。
        /// </summary>
        /// <param name="eventData">指针事件数据，包含拖拽起始位置、输入设备等信息</param>
        /// <param name="draggedCards">被拖拽的卡牌集合，包含从点击卡牌开始及其上方的所有卡牌</param>
        void BeginDrag(PointerEventData eventData, IList<Card> draggedCards);

        /// <summary>
        /// 拖拽中：更新被拖拽卡牌的位置，使其跟随指针移动。
        /// 在拖拽过程中持续调用（每帧或每次指针移动时），确保卡牌视觉上跟随用户操作。
        /// </summary>
        /// <param name="eventData">指针事件数据，包含当前指针位置、输入设备等信息</param>
        void Drag(PointerEventData eventData);

        /// <summary>
        /// 放置：将当前拖拽的卡牌放置到目标位置。
        /// 当用户释放指针时调用，执行卡牌放置到目标牌堆的逻辑。
        /// 此方法通常与游戏逻辑（如移动卡牌命令）配合使用。
        /// </summary>
        void Drop();

        /// <summary>
        /// 结束拖拽：清理拖拽状态，恢复被拖拽卡牌的原始位置（如果放置失败）。
        /// 在拖拽操作结束时调用，无论放置成功与否，用于重置拖拽相关的临时状态。
        /// </summary>
        void EndDrag();
    }
}