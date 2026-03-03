using System;
using DG.Tweening;
using Solitaire.Models;
using Solitaire.Services;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Solitaire.Presenters
{
    /// <summary>
    /// 卡牌呈现器：管理卡牌的视觉表现、动画和用户交互。
    /// 实现多种Unity接口以支持拖拽、点击等交互操作。
    /// 继承自IPoolable接口，支持通过Zenject对象池进行对象复用。
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CardPresenter
        : MonoBehaviour,
            IPoolable<Card.Suits, Card.Types, IMemoryPool>,
            IDisposable,
            IBeginDragHandler,
            IDragHandler,
            IEndDragHandler,
            IDropHandler,
            IPointerClickHandler
    {
        // 常量定义
        private const float DoubleClickInterval = 0.4f; // 双击识别时间间隔（秒）
        private const float MoveEpsilon = 0.00001f;    // 移动距离阈值，小于此值视为无移动
        private const int AnimOrder = 100;             // 动画期间的渲染顺序偏移量

        // 卡牌精灵渲染器：在编辑器中分配
        [Header("Sprites")]
        [SerializeField]
        private SpriteRenderer _back;   // 卡牌背面精灵

        [SerializeField]
        private SpriteRenderer _front;  // 卡牌正面背景精灵

        [SerializeField]
        private SpriteRenderer _type;   // 卡牌点数精灵（正面）

        [SerializeField]
        private SpriteRenderer _suit1;  // 卡牌花色精灵1（正面左上角）

        [SerializeField]
        private SpriteRenderer _suit2;  // 卡牌花色精灵2（正面右下角）

        // Zenject依赖注入
        [Inject]
        private readonly Card _card;           // 卡牌数据模型

        [Inject]
        private readonly Card.Config _config;  // 卡牌配置（动画时间、颜色、精灵等）

        [Inject]
        private readonly IDragAndDropHandler _dndHandler; // 拖放处理服务

        [Inject]
        private readonly Game _game;           // 游戏逻辑控制器

        // 私有字段
        private BoxCollider2D _collider;      // 2D碰撞器，用于检测点击和拖拽
        private float _lastClick;             // 上次点击时间，用于双击检测
        private IMemoryPool _pool;            // Zenject对象池引用
        private Transform _transform;         // 缓存Transform组件，优化性能
        private Tweener _tweenMove;           // 移动动画的Tweener实例
        private Tweener _tweenScale;          // 翻转动画的Tweener实例

        /// <summary>
        /// 卡牌模型属性：公开访问关联的卡牌数据模型
        /// </summary>
        public Card Card => _card;

        private void Start()
        {
            _collider = GetComponent<BoxCollider2D>();
            _transform = transform;

            // 订阅卡牌透明度变化，更新所有精灵的透明度
            _card.Alpha.Subscribe(UpdateAlpha).AddTo(this);
            
            // 订阅卡牌渲染顺序变化，更新所有精灵的排序层级
            _card.Order.Subscribe(UpdateOrder).AddTo(this);
            
            // 订阅卡牌可见性变化，启用或禁用所有精灵渲染器
            _card.IsVisible.Subscribe(UpdateVisiblity).AddTo(this);
            
            // 订阅卡牌可交互性变化，启用或禁用碰撞器
            _card.IsInteractable.Subscribe(UpdateInteractability).AddTo(this);
            
            // 订阅卡牌正反面变化，在满足条件时播放翻转动画
            _card.IsFaceUp.Where(CanFlip).Subscribe(AnimateFlip).AddTo(this);
            
            // 订阅卡牌位置变化，在满足条件时播放移动动画
            _card.Position.Where(CanMove).Subscribe(AnimateMove).AddTo(this);
        }

        #region IDisposable

        /// <summary>
        /// 实现IDisposable接口：将卡牌返回到对象池
        /// </summary>
        public void Dispose()
        {
            _pool.Despawn(this);
        }

        #endregion IDisposable

        /// <summary>
        /// 检查是否可以播放翻转动画：只在正反面状态与当前显示不一致时播放
        /// </summary>
        /// <param name="isFaceUp">目标状态（是否正面朝上）</param>
        /// <returns>如果需要播放翻转动画返回true，否则返回false</returns>
        private bool CanFlip(bool isFaceUp)
        {
            return (isFaceUp && !_front.gameObject.activeSelf)
                   || (!isFaceUp && !_back.gameObject.activeSelf);
        }

        /// <summary>
        /// 播放卡牌翻转动画：使用缩放X轴模拟3D翻转效果
        /// 动画分为两个阶段：从1缩放到0，再从0缩放到1，中间切换正反面显示
        /// </summary>
        /// <param name="isFaceUp">目标状态（是否正面朝上）</param>
        private void AnimateFlip(bool isFaceUp)
        {
            // 缩放X轴从1到0再回到1，在中间点切换正反面精灵
            // 这在2D中创造了卡牌翻转的视觉错觉
            if (_tweenScale == null)
            {
                _tweenScale = _transform
                    .DOScaleX(0f, _config.AnimationDuration / 2f) // 第一阶段：缩放到0
                    .SetLoops(2, LoopType.Yoyo)                   // 循环两次，形成往返动画
                    .SetEase(Ease.Linear)                         // 线性缓动，保持匀速
                    .SetAutoKill(false)                           // 不自动销毁，可重复使用
                    .OnStepComplete(() => Flip(_card.IsFaceUp.Value)) // 每阶段完成时切换正反面
                    .OnComplete(() => _transform.localScale = Vector3.one); // 动画完成后恢复缩放
            }
            else
            {
                _tweenScale.Restart(); // 重用现有Tweener，重启动画
            }
        }

        /// <summary>
        /// 检查是否可以播放移动动画：只在移动距离超过阈值时播放
        /// </summary>
        /// <param name="position">目标位置</param>
        /// <returns>如果需要播放移动动画返回true，否则返回false</returns>
        private bool CanMove(Vector3 position)
        {
            return Vector3.SqrMagnitude(position - _transform.position) > MoveEpsilon;
        }

        /// <summary>
        /// 播放卡牌移动动画：平滑移动到目标位置
        /// 如果卡牌正在被拖拽，则立即更新位置；否则播放补间动画
        /// </summary>
        /// <param name="position">目标位置</param>
        private void AnimateMove(Vector3 position)
        {
            if (_card.IsDragged)
            {
                // 卡牌正在被拖拽时，立即更新位置以获得最佳响应性
                _transform.position = position;
            }
            else
            {
                // 播放平滑移动动画，同时在动画开始和结束时调整渲染顺序
                if (_tweenMove == null)
                {
                    _tweenMove = _transform
                        .DOLocalMove(position, _config.AnimationDuration) // 移动到目标位置
                        .SetEase(Ease.OutQuad)                            // 使用缓出二次曲线
                        .SetAutoKill(false)                               // 不自动销毁，可重复使用
                        .OnRewind(() =>                                   // 动画开始时（或倒放时）
                        {
                            // 保存当前渲染顺序，并临时设置为动画顺序（确保卡牌在动画期间显示在最上层）
                            _card.OrderToRestore = _card.IsInPile
                                ? _card.Pile.Cards.IndexOf(_card)
                                : _card.Order.Value;
                            _card.Order.Value = AnimOrder + _card.OrderToRestore;
                        })
                        .OnComplete(() =>                                 // 动画完成时
                        {
                            // 恢复原始渲染顺序
                            _card.Order.Value = _card.OrderToRestore;
                        });
                }
                else
                {
                    // 重用现有Tweener，更新目标位置并重启动画
                    _tweenMove.ChangeEndValue(position, true).Restart();
                }
            }
        }

        /// <summary>
        /// 更新卡牌渲染顺序：设置所有精灵的排序层级
        /// 每个卡牌层级乘以10，为同一卡牌的不同精灵留出层级空间
        /// </summary>
        /// <param name="order">卡牌的渲染顺序（由牌堆决定）</param>
        private void UpdateOrder(int order)
        {
            // 更新每个精灵的排序层级
            var sortingOrder = order * 10;
            _back.sortingOrder = sortingOrder;
            _front.sortingOrder = sortingOrder;
            _type.sortingOrder = sortingOrder + 1;
            _suit1.sortingOrder = sortingOrder + 1;
            _suit2.sortingOrder = sortingOrder + 1;
        }

        /// <summary>
        /// 更新卡牌透明度：设置所有精灵的透明度
        /// 用于实现卡牌的淡入淡出效果
        /// </summary>
        /// <param name="alpha">透明度值（0-1）</param>
        private void UpdateAlpha(float alpha)
        {
            var color = _back.color;
            color.a = alpha;
            _back.color = color;

            color = _front.color;
            color.a = alpha;
            _front.color = color;

            color = _type.color;
            color.a = alpha;
            _type.color = color;

            color = _suit1.color;
            color.a = alpha;
            _suit1.color = color;

            color = _suit2.color;
            color.a = alpha;
            _suit2.color = color;
        }

        /// <summary>
        /// 更新卡牌可见性：启用或禁用所有精灵渲染器
        /// 用于隐藏或显示卡牌
        /// </summary>
        /// <param name="isVisible">是否可见</param>
        private void UpdateVisiblity(bool isVisible)
        {
            _back.enabled = isVisible;
            _front.enabled = isVisible;
            _type.enabled = isVisible;
            _suit1.enabled = isVisible;
            _suit2.enabled = isVisible;
        }

        /// <summary>
        /// 更新卡牌可交互性：启用或禁用碰撞器
        /// 控制卡牌是否可被点击和拖拽
        /// </summary>
        /// <param name="isInteractable">是否可交互</param>
        private void UpdateInteractability(bool isInteractable)
        {
            _collider.enabled = isInteractable;
        }

        /// <summary>
        /// 初始化卡牌外观：根据卡牌的花色和点数设置对应的精灵和颜色
        /// </summary>
        private void Initialize()
        {
            // 设置游戏对象名称，便于调试
            name = $"Card_{_card.Suit}_{_card.Type}";

            // 更新花色精灵：两个位置使用相同的花色精灵
            var spriteSuit = _config.SuitSprites[(int)_card.Suit];
            _suit1.sprite = spriteSuit;
            _suit2.sprite = spriteSuit;

            // 更新点数精灵和颜色：根据花色设置颜色（红/黑）
            var color = _config.Colors[(int)_card.Suit];
            var spriteType = _config.TypeSprites[(int)_card.Type];
            _type.sprite = spriteType;
            _type.color = color;
        }

        /// <summary>
        /// 切换卡牌正反面显示：不播放动画，直接切换
        /// </summary>
        /// <param name="isFaceUp">是否显示正面</param>
        public void Flip(bool isFaceUp)
        {
            _back.gameObject.SetActive(!isFaceUp);
            _front.gameObject.SetActive(isFaceUp);
        }

        /// <summary>
        /// Zenject工厂类占位符，用于创建CardPresenter实例
        /// </summary>
        public class Factory : PlaceholderFactory<Card.Suits, Card.Types, CardPresenter> { }

        #region IEventSystemHandlers

        /// <summary>
        /// 开始拖拽事件处理：如果卡牌可移动，则通知拖放处理器开始拖拽
        /// </summary>
        /// <param name="eventData">指针事件数据</param>
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_card.IsMoveable)
            {
                // 通知拖放处理器开始拖拽这叠卡牌（从当前卡牌开始及其上方的所有卡牌）
                _dndHandler.BeginDrag(eventData, _card.Pile.SplitAt(_card));
                _card.IsInteractable.Value = false; // 拖拽期间禁用交互
            }
        }

        /// <summary>
        /// 拖拽事件处理：如果卡牌可移动，则通知拖放处理器更新拖拽位置
        /// </summary>
        /// <param name="eventData">指针事件数据</param>
        public void OnDrag(PointerEventData eventData)
        {
            if (_card.IsMoveable)
                _dndHandler.Drag(eventData);
        }

        /// <summary>
        /// 结束拖拽事件处理：如果卡牌可移动，则通知拖放处理器结束拖拽
        /// </summary>
        /// <param name="eventData">指针事件数据</param>
        public void OnEndDrag(PointerEventData eventData)
        {
            if (_card.IsMoveable)
            {
                _dndHandler.EndDrag();
                _card.IsInteractable.Value = true; // 拖拽结束后恢复交互
            }
        }

        /// <summary>
        /// 放置事件处理：当其他卡牌被拖拽到此卡牌上时触发
        /// 检查被拖拽的卡牌是否可以放置到此卡牌所在的牌堆
        /// </summary>
        /// <param name="eventData">指针事件数据，包含被拖拽的对象</param>
        public void OnDrop(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerDrag == null)
                return;

            // 检查被拖拽的是否为卡牌且可以放置到当前牌堆
            if (
                eventData.pointerDrag.TryGetComponent(out CardPresenter cardPresenter)
                && _card.Pile.CanAddCard(cardPresenter.Card)
            )
            {
                _dndHandler.Drop(); // 通知拖放处理器放置完成
                _game.MoveCard(cardPresenter.Card, _card.Pile); // 执行移动卡牌逻辑
            }
            else
            {
                _game.PlayErrorSfx(); // 无效操作，播放错误音效
            }
        }

        /// <summary>
        /// 点击事件处理：支持单击和双击操作
        /// 单击：如果卡牌可抽取，则抽牌
        /// 双击：如果卡牌可移动，则尝试自动移动到有效位置
        /// </summary>
        /// <param name="eventData">指针事件数据</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null)
                return;

            if (_card.IsDrawable)
            {
                // 单击可抽取的卡牌（发牌堆顶部的背面卡牌）
                _game.DrawCard();
            }
            else if (_lastClick + DoubleClickInterval > Time.time)
            {
                // 双击检测：在时间间隔内再次点击
                if (_card.IsMoveable)
                    // 双击可移动的卡牌，尝试自动移动到有效位置
                    _game.MoveCard(_card, null);
                else
                    _game.PlayErrorSfx(); // 无效操作，播放错误音效
            }

            _lastClick = Time.time; // 记录点击时间，用于双击检测
        }

        #endregion IEventSystemHandlers

        #region IPoolable

        /// <summary>
        /// 对象从池中生成时调用：初始化卡牌模型和外观
        /// </summary>
        /// <param name="suit">卡牌花色</param>
        /// <param name="type">卡牌点数</param>
        /// <param name="pool">对象池引用</param>
        public void OnSpawned(Card.Suits suit, Card.Types type, IMemoryPool pool)
        {
            // 保存对象池引用
            _pool = pool;
            
            // 初始化卡牌模型数据
            _card.Init(suit, type);
            
            // 初始化卡牌外观
            Initialize();
        }

        /// <summary>
        /// 对象被回收到池中时调用：重置卡牌模型状态
        /// </summary>
        public void OnDespawned()
        {
            // 清除对象池引用
            _pool = null;
            
            // 重置卡牌模型到初始状态
            _card.Reset(Vector3.zero);
        }

        #endregion IPoolable
    }
}
