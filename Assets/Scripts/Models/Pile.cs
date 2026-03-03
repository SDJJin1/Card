using System.Collections.Generic;
using UnityEngine;

namespace Solitaire.Models
{
    /// <summary>
    /// 牌堆模型：表示游戏中的一个牌堆，管理牌堆中的卡牌、布局和交互逻辑。
    /// 支持多种牌堆类型（发牌堆、弃牌堆、基础牌堆、桌面牌堆）和多种卡牌排列方式。
    /// 负责卡牌的添加、移除、位置计算和规则验证。
    /// </summary>
    public class Pile
    {
        /// <summary>
        /// 卡牌排列方式枚举：定义牌堆中卡牌的视觉排列方式
        /// </summary>
        public enum CardArrangement
        {
            Stack,     // 堆叠：卡牌完全重叠，只有最上面的牌可见
            Waterfall, // 瀑布式：卡牌部分重叠，形成阶梯状排列
            TopThree   // 顶部三张：弃牌堆的排列方式，只显示最上面的三张牌
        }

        /// <summary>
        /// 牌堆类型枚举：定义牌堆在游戏中的功能类型
        /// </summary>
        public enum PileType
        {
            Stock,      // 发牌堆：未使用的牌堆，从顶部抽牌
            Waste,      // 弃牌堆：从发牌堆抽出的牌堆
            Foundation, // 基础牌堆：按花色和点数顺序收集A到K的牌堆
            Tableau     // 桌面牌堆：游戏的主要区域，按红黑交替和点数降序排列
        }

        // 常量定义：卡牌位置计算的偏移量
        private const float Depth = 0.005f;           // 深度偏移（Z轴），用于创建3D堆叠效果
        private const float VertFaceUp = 0.5f;       // 正面朝上卡牌的垂直偏移
        private const float VertFaceDown = 0.2f;     // 背面朝上卡牌的垂直偏移
        private const float Horizontal = 0.3f;       // 水平偏移，用于TopThree排列

        // 私有字段
        private readonly List<Card> _splitCards;     // 临时列表，用于分割牌堆时存储卡牌

        /// <summary>
        /// 构造函数：初始化卡牌列表和临时分割列表
        /// </summary>
        public Pile()
        {
            Cards = new List<Card>();
            _splitCards = new List<Card>();
        }

        // 公共属性
        public PileType Type { get; private set; }                   // 牌堆类型
        public CardArrangement Arrangement { get; private set; }     // 卡牌排列方式
        public Vector3 Position { get; private set; }                // 牌堆在场景中的位置
        public List<Card> Cards { get; }                            // 牌堆中的卡牌列表

        // 计算属性
        public bool HasCards => Cards.Count > 0;                     // 牌堆是否有卡牌
        public bool IsStock => Type == PileType.Stock;               // 是否是发牌堆
        public bool IsWaste => Type == PileType.Waste;               // 是否是弃牌堆
        public bool IsFoundation => Type == PileType.Foundation;     // 是否是基础牌堆
        public bool IsTableau => Type == PileType.Tableau;           // 是否是桌面牌堆
        // 偏移量属性（公开给外部访问）
        public float OffsetDepth => Depth;
        public float OffsetVertFaceUp => VertFaceUp;
        public float OffsetVertFaceDown => VertFaceDown;
        public float OffsetHorizontal => Horizontal;

        /// <summary>
        /// 初始化牌堆：设置牌堆类型、排列方式和位置
        /// </summary>
        /// <param name="type">牌堆类型</param>
        /// <param name="arrangement">卡牌排列方式</param>
        /// <param name="position">牌堆位置</param>
        public void Init(PileType type, CardArrangement arrangement, Vector3 position)
        {
            Type = type;
            Arrangement = arrangement;
            Position = position;
        }

        /// <summary>
        /// 重置牌堆：清空所有卡牌
        /// </summary>
        public void Reset()
        {
            Cards.Clear();
        }

        /// <summary>
        /// 获取牌堆底部的卡牌（列表中的第一张）
        /// </summary>
        /// <returns>底部卡牌，如果牌堆为空则返回null</returns>
        public Card BottomCard()
        {
            return HasCards ? Cards[0] : null;
        }

        /// <summary>
        /// 获取牌堆顶部的卡牌（列表中的最后一张）
        /// </summary>
        /// <returns>顶部卡牌，如果牌堆为空则返回null</returns>
        public Card TopCard()
        {
            return HasCards ? Cards[^1] : null;
        }

        /// <summary>
        /// 判断是否可以将指定卡牌添加到当前牌堆（根据游戏规则）
        /// </summary>
        /// <param name="card">要添加的卡牌</param>
        /// <returns>如果可以添加返回true，否则返回false</returns>
        public bool CanAddCard(Card card)
        {
            var topCard = TopCard();

            switch (Type)
            {
                case PileType.Stock:
                    // 发牌堆不允许添加卡牌
                    return false;

                case PileType.Waste:
                    // 弃牌堆不允许添加卡牌
                    return false;

                case PileType.Foundation:
                    // 基础牌堆规则：
                    // 1. 如果牌堆为空，只能添加A
                    // 2. 如果牌堆不为空，只能添加同花色且点数递增1的牌
                    if (topCard == null && card.Type == Card.Types.Ace)
                        return true;

                    if (
                        topCard != null
                        && topCard.Suit == card.Suit
                        && topCard.Type == card.Type - 1
                        && card.IsOnTop
                    )
                        return true;

                    return false;

                case PileType.Tableau:
                    // 桌面牌堆规则：
                    // 1. 如果牌堆为空，只能添加K
                    // 2. 如果牌堆不为空，只能添加点数递减1且红黑花色交替的牌
                    if (topCard == null && card.Type == Card.Types.King)
                        return true;

                    if (
                        topCard != null
                        && topCard.Type == card.Type + 1
                        && (
                            ((int)topCard.Suit / 2 == 0 && (int)card.Suit / 2 == 1)
                            || ((int)topCard.Suit / 2 == 1 && (int)card.Suit / 2 == 0)
                        )
                    )
                        return true;

                    return false;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 添加单张卡牌到牌堆：更新卡牌引用、位置和可见性
        /// </summary>
        /// <param name="card">要添加的卡牌</param>
        public void AddCard(Card card)
        {
            if (card == null)
                return;

            // 如果卡牌已经在其他牌堆中，先从原牌堆移除
            if (card.IsInPile)
                card.Pile.RemoveCard(card);

            // 更新卡牌的牌堆引用
            card.Pile = this;
            Cards.Add(card);

            // 设置卡牌的渲染顺序
            card.Order.Value = Cards.Count - 1;

            // 根据排列方式更新卡牌位置
            if (Arrangement == CardArrangement.TopThree && Cards.Count > 3)
            {
                // TopThree排列：当卡牌超过3张时，更新最后三张卡牌的位置
                for (var i = Cards.Count - 3; i < Cards.Count; i++)
                    UpdateCardPosition(Cards[i]);
            }
            else
            {
                // 其他排列方式：只更新新添加的卡牌位置
                UpdateCardPosition(card);
            }

            // 根据排列方式设置前面卡牌的可见性和交互性
            if (Arrangement == CardArrangement.Stack && Cards.Count >= 3)
            {
                // Stack排列：倒数第三张卡牌不可见且不可交互
                var thirdFromTop = Cards[^3];
                thirdFromTop.IsVisible.Value = false;
                thirdFromTop.IsInteractable.Value = false;
            }
            else if (Arrangement == CardArrangement.TopThree && Cards.Count >= 7)
            {
                // TopThree排列：倒数第七张卡牌不可见且不可交互
                var fifthFromTop = Cards[^7];
                fifthFromTop.IsVisible.Value = false;
                fifthFromTop.IsInteractable.Value = false;
            }
        }

        /// <summary>
        /// 从牌堆中移除单张卡牌
        /// </summary>
        /// <param name="card">要移除的卡牌</param>
        public void RemoveCard(Card card)
        {
            if (card == null)
                return;

            // 从卡牌列表中移除，并清空卡牌的牌堆引用
            if (Cards.Remove(card))
                card.Pile = null;

            // TopThree排列：移除卡牌后更新最后两张卡牌的位置
            if (Arrangement == CardArrangement.TopThree && Cards.Count > 2)
            {
                for (var i = Cards.Count - 1; i >= Cards.Count - 2; i--)
                    UpdateCardPosition(Cards[i]);
            }

            // 根据排列方式设置前面卡牌的可见性和交互性
            if (Arrangement == CardArrangement.Stack && Cards.Count >= 2)
            {
                // Stack排列：倒数第二张卡牌变为可见且可交互
                var secondFromTop = Cards[^2];
                secondFromTop.IsVisible.Value = true;
                secondFromTop.IsInteractable.Value = true;
            }
            else if (Arrangement == CardArrangement.TopThree && Cards.Count >= 3)
            {
                // TopThree排列：倒数第三张卡牌变为可见且可交互
                var thirdFromTop = Cards[^3];
                thirdFromTop.IsVisible.Value = true;
                thirdFromTop.IsInteractable.Value = true;
            }
        }

        /// <summary>
        /// 批量添加卡牌到牌堆
        /// </summary>
        /// <param name="cards">要添加的卡牌列表</param>
        public void AddCards(IList<Card> cards)
        {
            if (cards == null)
                return;

            for (var i = 0; i < cards.Count; i++)
                AddCard(cards[i]);
        }

        /// <summary>
        /// 批量从牌堆中移除卡牌
        /// </summary>
        /// <param name="cards">要移除的卡牌列表</param>
        public void RemoveCards(IList<Card> cards)
        {
            if (cards == null)
                return;

            for (var i = 0; i < cards.Count; i++)
                RemoveCard(cards[i]);
        }

        /// <summary>
        /// 从指定卡牌处分割牌堆：返回从指定卡牌开始到牌堆顶部的所有卡牌
        /// </summary>
        /// <param name="card">分割起始卡牌</param>
        /// <returns>分割出的卡牌列表，如果卡牌不在牌堆中则返回null</returns>
        public IList<Card> SplitAt(Card card)
        {
            var index = Cards.IndexOf(card);

            if (index < 0 || index >= Cards.Count)
                return null;

            _splitCards.Clear();

            // 从指定索引开始，添加所有后续卡牌到临时列表
            for (var i = index; i < Cards.Count; i++)
                _splitCards.Add(Cards[i]);

            return _splitCards;
        }

        /// <summary>
        /// 更新牌堆位置：重新计算所有卡牌的位置
        /// </summary>
        /// <param name="position">新的牌堆位置</param>
        public void UpdatePosition(Vector3 position)
        {
            Position = position;

            for (var i = 0; i < Cards.Count; i++)
                UpdateCardPosition(Cards[i]);
        }

        /// <summary>
        /// 计算卡牌在牌堆中的位置：根据排列方式、索引和前一卡牌计算位置
        /// </summary>
        /// <param name="index">卡牌在列表中的索引</param>
        /// <param name="count">牌堆中卡牌的总数</param>
        /// <param name="prevCard">前一张卡牌（用于瀑布式排列计算垂直偏移）</param>
        /// <returns>卡牌的世界坐标位置</returns>
        public Vector3 CalculateCardPosition(int index, int count, Card prevCard)
        {
            switch (Arrangement)
            {
                case CardArrangement.Stack:
                    // 堆叠排列：卡牌在Z轴方向堆叠
                    return Position + OffsetDepth * (index + 1) * Vector3.back;

                case CardArrangement.Waterfall:
                    // 瀑布式排列：卡牌在Z轴和Y轴方向形成阶梯
                    var verticalOffset = 0f;

                    if (prevCard != null)
                        verticalOffset =
                            Mathf.Abs(prevCard.Position.Value.y - Position.y)
                            + (prevCard.IsFaceUp.Value ? OffsetVertFaceUp : OffsetVertFaceDown);

                    return Position
                           + OffsetDepth * (index + 1) * Vector3.back
                           + verticalOffset * Vector3.down;

                case CardArrangement.TopThree:
                    // 顶部三张排列：卡牌在Z轴和X轴方向排列，最多显示三张
                    float horizontalOffset;

                    if (count > 3)
                        // 超过3张时，只显示最上面的三张
                        horizontalOffset = (3 - Mathf.Min(3, count - index)) * OffsetHorizontal;
                    else
                        // 3张或更少时，正常排列
                        horizontalOffset = index * OffsetHorizontal;

                    return Position
                           + OffsetDepth * (index + 1) * Vector3.back
                           + horizontalOffset * Vector3.right;

                default:
                    return Vector3.zero;
            }
        }

        /// <summary>
        /// 更新单张卡牌的位置：调用CalculateCardPosition计算并设置卡牌位置
        /// </summary>
        /// <param name="card">要更新位置的卡牌</param>
        private void UpdateCardPosition(Card card)
        {
            var count = Cards.Count;
            var index = Cards.IndexOf(card);
            var prevCard = index > 0 ? Cards[index - 1] : null;
            card.Position.Value = CalculateCardPosition(index, count, prevCard);
        }

        /// <summary>
        /// 字符串表示：返回牌堆类型的字符串，用于调试
        /// </summary>
        /// <returns>牌堆类型的字符串</returns>
        public override string ToString()
        {
            return $"{Type}";
        }
    }
}
