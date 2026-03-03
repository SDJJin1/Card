using Solitaire.Models;
using Solitaire.Services;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 牌堆呈现器：管理牌堆的视觉表现、位置布局和用户交互。
    /// 实现IDropHandler和IPointerClickHandler接口，支持卡牌放置和点击交互。
    /// 根据屏幕方向调整牌堆位置，并将用户交互转发给游戏逻辑。
    /// </summary>
    public class PilePresenter : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        // 牌堆配置序列化字段：在编辑器中设置
        [SerializeField]
        private Pile.PileType Type; // 牌堆类型：Stock、Waste、Foundation、Tableau

        [SerializeField]
        private Pile.CardArrangement Arrangement; // 卡牌排列方式：Stack、Waterfall、TopThree

        [SerializeField]
        private Vector3 PosPortrait;  // 竖屏模式下的牌堆位置

        [SerializeField]
        private Vector3 PosLandscape; // 横屏模式下的牌堆位置

        // Zenject依赖注入
        [Inject]
        private readonly IDragAndDropHandler _dndHandler; // 拖放处理服务

        [Inject]
        private readonly Game _game;  // 游戏逻辑控制器

        [Inject]
        private readonly OrientationState _orientation; // 屏幕方向状态

        [Inject]
        private readonly Pile _pile;  // 牌堆数据模型

        /// <summary>
        /// 牌堆模型属性：公开访问关联的牌堆数据模型
        /// 允许其他组件获取牌堆模型，但不允许直接修改
        /// </summary>
        public Pile Pile => _pile;

        private void Awake()
        {
            _pile.Init(Type, Arrangement, transform.position);
        }

        private void Start()
        {
            // 监听屏幕方向变化，更新牌堆布局
            _orientation.State.Subscribe(UpdateLayout).AddTo(this);
        }

        /// <summary>
        /// 放置事件处理：当卡牌被拖拽到此牌堆上释放时触发
        /// 检查被拖拽的卡牌是否可以放置到此牌堆，如果可以则执行移动操作
        /// </summary>
        /// <param name="eventData">指针事件数据，包含被拖拽的对象</param>
        public void OnDrop(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerDrag == null)
                return;

            // 检查被拖拽的是否为卡牌且可以放置到当前牌堆
            if (
                eventData.pointerDrag.TryGetComponent(out CardPresenter cardPresenter)
                && _pile.CanAddCard(cardPresenter.Card)
            )
            {
                _dndHandler.Drop(); // 通知拖放处理器放置完成
                _game.MoveCard(cardPresenter.Card, _pile); // 执行移动卡牌逻辑
            }
            else
            {
                _game.PlayErrorSfx(); // 无效操作，播放错误音效
            }
        }

        /// <summary>
        /// 点击事件处理：处理牌堆的点击事件
        /// 当前仅处理发牌堆（Stock）的单击事件，用于重新填充发牌堆
        /// </summary>
        /// <param name="eventData">指针事件数据，包含点击信息</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            // 处理发牌堆的单击事件：重新填充发牌堆
            if (eventData?.clickCount == 1 && _pile.IsStock)
                _game.RefillStock();
        }

        /// <summary>
        /// 更新牌堆布局：根据屏幕方向调整牌堆位置
        /// 更新Transform位置和牌堆模型中的位置，确保视觉和逻辑一致
        /// </summary>
        /// <param name="orientation">当前屏幕方向</param>
        private void UpdateLayout(Orientation orientation)
        {
            // 根据屏幕方向选择对应的位置
            var position = orientation == Orientation.Landscape ? PosLandscape : PosPortrait;

            // 更新游戏对象位置
            transform.position = position;
            
            // 更新牌堆模型中的位置，并自动更新所有卡牌位置
            _pile.UpdatePosition(position);
        }
    }
}
