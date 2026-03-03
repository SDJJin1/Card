namespace Solitaire.Models
{
    /// <summary>
    /// 提示信息类：表示一个有效的移动提示。
    /// 包含要移动的卡牌和目标牌堆，用于提示玩家可能的移动步骤。
    /// </summary>
    public class Hint
    {
        /// <summary>
        /// 要移动的卡牌：提示中建议移动的卡牌。
        /// 可能为单张牌，也可能是一叠牌中的最上面一张（连带其下方的牌一起移动）。
        /// </summary>
        public Card Card { get; set; }
        
        /// <summary>
        /// 目标牌堆：提示中建议将卡牌移动到的目标牌堆。
        /// 根据游戏规则，目标牌堆必须是基础牌堆或桌面牌堆中的有效位置。
        /// </summary>
        public Pile Pile { get; set; }
    }
}
