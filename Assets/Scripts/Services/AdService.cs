using UnityEngine;
using UnityEngine.Advertisements;
using Zenject;

namespace Solitaire.Services
{
    /// <summary>
    /// Unity广告服务：管理游戏中的横幅广告显示和隐藏。
    /// 实现IInitializable接口，在Zenject容器初始化时自动调用Initialize方法。
    /// 实现IUnityAdsInitializationListener接口，监听Unity Ads初始化状态。
    /// 实现IAdService接口，提供统一的广告服务接口。
    /// 注意：不同平台使用不同的Game ID，通过预处理指令进行区分。
    /// </summary>
    public class AdService : IInitializable, IUnityAdsInitializationListener, IAdService
    {
        // 平台相关配置：通过预处理指令区分不同平台的Game ID和广告位ID
#if UNITY_ANDROID
        private const string GameId = "4848282";               // Android平台的Unity Ads游戏ID
        private const string PlacementId = "Banner_Android";  // Android平台的横幅广告位ID
#elif UNITY_IOS
        private const string GameId = "4848283";               // iOS平台的Unity Ads游戏ID
        private const string PlacementId = "Banner_iOS";      // iOS平台的横幅广告位ID
#else
        private const string GameId = "unsupported_platform";  // 其他平台（如编辑器）的占位ID
        private const string PlacementId = "Banner";          // 其他平台的横幅广告位ID
#endif

        /// <summary>
        /// Zenject初始化方法：在Zenject容器初始化此服务时调用。
        /// 检查当前平台是否支持Unity Ads，如果支持则初始化Unity Ads服务。
        /// </summary>
        public void Initialize()
        {
            if (!Advertisement.isSupported)
                return;

            Advertisement.Initialize(GameId, true, this);
        }

        /// <summary>
        /// Unity Ads初始化成功回调：当Unity Ads成功初始化时调用。
        /// 初始化完成后显示横幅广告。
        /// </summary>
        public void OnInitializationComplete()
        {
            ShowBanner();
        }

        /// <summary>
        /// Unity Ads初始化失败回调：当Unity Ads初始化失败时调用。
        /// 记录错误日志，便于调试和问题排查。
        /// </summary>
        /// <param name="error">初始化错误类型</param>
        /// <param name="message">错误消息</param>
        public void OnInitializationFailed(UnityAdsInitializationError error, string message)
        {
            Debug.LogError($"{error}: {message}");
        }

        /// <summary>
        /// 显示横幅广告：在屏幕底部中心位置显示横幅广告。
        /// 如果当前平台不支持Unity Ads，则不会执行任何操作。
        /// 横幅广告会持续显示直到调用HideBanner方法。
        /// </summary>
        public void ShowBanner()
        {
            if (!Advertisement.isSupported)
                return;

            Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
            Advertisement.Banner.Show(PlacementId);
        }

        /// <summary>
        /// 隐藏横幅广告：隐藏当前显示的横幅广告。
        /// 如果当前平台不支持Unity Ads，则不会执行任何操作。
        /// 隐藏后可以通过ShowBanner方法重新显示。
        /// </summary>
        public void HideBanner()
        {
            if (!Advertisement.isSupported)
                return;

            Advertisement.Banner.Hide();
        }
    }
}