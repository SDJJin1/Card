namespace Solitaire.Services
{
    /// <summary>
    /// 广告服务接口：定义广告横幅的显示和隐藏操作。
    /// 此接口为广告功能提供抽象层，允许在不同广告平台（如AdMob、Unity Ads等）之间切换实现。
    /// 具体的广告服务实现应注入到此接口，以实现游戏与广告系统的解耦。
    /// </summary>
    public interface IAdService
    {
        /// <summary>
        /// 隐藏广告横幅：从屏幕中移除当前显示的横幅广告。
        /// 通常在游戏进行中、弹窗显示或用户付费去广告时调用。
        /// </summary>
        void HideBanner();

        /// <summary>
        /// 显示广告横幅：在屏幕底部或顶部显示横幅广告。
        /// 通常在游戏暂停、主菜单界面或适当的时间点调用，以最大化广告收益同时减少对用户体验的影响。
        /// </summary>
        void ShowBanner();
    }
}
