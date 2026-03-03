using Solitaire.Helpers;

namespace Solitaire.Models
{
    /// <summary>
    /// 屏幕方向枚举：定义可能的屏幕方向状态。
    /// </summary>
    public enum Orientation
    {
        Unknown,    // 未知方向（初始状态或无法确定）
        Portrait,   // 竖屏方向
        Landscape   // 横屏方向
    }

    /// <summary>
    /// 屏幕方向状态管理器：管理当前设备的屏幕方向状态。
    /// 继承自StateModel<Orientation>，使用响应式属性State来跟踪和通知方向变化。
    /// 初始状态为Orientation.Unknown，随后由OrientationService检测并更新。
    /// </summary>
    public class OrientationState : StateModel<Orientation>
    {
        /// <summary>
        /// 构造函数：使用初始状态Orientation.Unknown初始化屏幕方向状态。
        /// </summary>
        public OrientationState()
            : base(Orientation.Unknown) { }
    }
}
