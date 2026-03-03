using System;
using UniRx;
using UnityEngine;

namespace Solitaire.Models
{
    /// <summary>
    /// 卡牌模型：表示游戏中的一张扑克牌，包含花色、点数、状态属性和行为方法。
    /// 使用UniRx的响应式属性，支持状态变化的观察和通知。
    /// </summary>
    public class Card
    {
        /// <summary>
        /// 花色枚举：定义扑克牌的四种花色
        /// </summary>
        public enum Suits : byte
        {
            Spade,   // 黑桃
            Club,    // 梅花
            Heart,   // 红心
            Diamond  // 方块
        }

        /// <summary>
        /// 点数枚举：定义扑克牌的13种点数（从A到K）
        /// </summary>
        public enum Types : byte
        {
            Ace,
            Two,
            Three,
            Four,
            Five,
            Six,
            Seven,
            Eight,
            Nine,
            Ten,
            Jack,
            Queen,
            King
        }

        /// <summary>
        /// 构造函数：初始化所有响应式属性
        /// </summary>
        public Card()
        {
            IsFaceUp = new BoolReactiveProperty();        // 牌面是否朝上
            Position = new Vector3ReactiveProperty();     // 卡牌位置
            Order = new IntReactiveProperty();            // 渲染顺序（用于堆叠）
            Alpha = new FloatReactiveProperty(1);         // 透明度
            IsVisible = new BoolReactiveProperty(true);   // 是否可见
            IsInteractable = new BoolReactiveProperty(true); // 是否可交互
        }

        // 基础属性：花色和点数（初始化后不可变）
        public Suits Suit { get; private set; }
        public Types Type { get; private set; }

        // 响应式状态属性：用于UI绑定和状态观察
        public BoolReactiveProperty IsFaceUp { get; }
        public Vector3ReactiveProperty Position { get; }
        public IntReactiveProperty Order { get; }
        public FloatReactiveProperty Alpha { get; }
        public BoolReactiveProperty IsVisible { get; }
        public BoolReactiveProperty IsInteractable { get; }

        // 运行时状态属性
        public Pile Pile { get; set; }                    // 所属牌堆
        public Vector3 DragOrigin { get; set; }           // 拖拽起始位置
        public Vector3 DragOffset { get; set; }           // 拖拽偏移量
        public int OrderToRestore { get; set; }           // 拖拽前保存的渲染顺序
        public bool IsDragged { get; set; }               // 是否正在被拖拽

        // 计算属性：基于当前状态判断卡牌的位置和交互状态
        public bool IsInPile => Pile != null;                              // 是否在牌堆中
        public bool IsOnBottom => Pile.BottomCard() == this;               // 是否在牌堆底部
        public bool IsOnTop => Pile.TopCard() == this;                     // 是否在牌堆顶部
        public bool IsMoveable =>                                          // 是否可移动
            IsInPile
            && ((Pile.IsWaste && IsOnTop && IsFaceUp.Value) || (!Pile.IsWaste && IsFaceUp.Value));
        public bool IsDrawable => IsInPile && Pile.IsStock && IsOnTop && !IsFaceUp.Value; // 是否可抽取

        /// <summary>
        /// 初始化卡牌：设置花色和点数（通常在卡牌创建时调用一次）
        /// </summary>
        /// <param name="suit">花色</param>
        /// <param name="type">点数</param>
        public void Init(Suits suit, Types type)
        {
            Suit = suit;
            Type = type;
        }

        /// <summary>
        /// 重置卡牌状态：将卡牌恢复到初始状态，准备重新使用
        /// </summary>
        /// <param name="position">重置后的位置</param>
        public void Reset(Vector3 position)
        {
            Pile = null;
            IsFaceUp.Value = false;
            Position.Value = position;
            Order.Value = 0;
            Alpha.Value = 1f;
            IsVisible.Value = true;
            IsInteractable.Value = true;
            DragOrigin = Vector3.zero;
            DragOffset = Vector3.zero;
            OrderToRestore = 0;
            IsDragged = false;
        }

        /// <summary>
        /// 获取卡牌点数（用于计分和规则判断）
        /// 按21点规则：J、Q、K为10点，A为11点，其他为对应数字
        /// </summary>
        /// <returns>卡牌点数</returns>
        public int GetValue()
        {
            if (Type == Types.Jack || Type == Types.Queen || Type == Types.King)
                return 10;

            if (Type == Types.Ace)
                return 11;

            return (int)Type + 1;  // Types枚举从0开始，所以需要+1得到实际数字
        }

        /// <summary>
        /// 翻转卡牌：切换牌面朝向
        /// </summary>
        public void Flip()
        {
            IsFaceUp.Value = !IsFaceUp.Value;
        }

        /// <summary>
        /// 字符串表示：用于调试和日志输出
        /// </summary>
        /// <returns>格式为"花色 点数"的字符串</returns>
        public override string ToString()
        {
            return $"{Suit} {Type}";
        }

        /// <summary>
        /// 卡牌配置类：通过ScriptableObject在编辑器中配置卡牌外观和动画
        /// </summary>
        [Serializable]
        public class Config
        {
            public float AnimationDuration = 0.5f;  // 动画持续时间
            public Color[] Colors;                  // 花色颜色数组（如黑桃和梅花为黑色，红心和方块为红色）
            public Sprite[] SuitSprites;           // 花色精灵数组
            public Sprite[] TypeSprites;           // 点数精灵数组
        }
    }
}
