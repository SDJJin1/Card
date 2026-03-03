using Solitaire.Models;
using UnityEngine;
using Zenject;

namespace Solitaire.Services
{
    /// <summary>
    /// 屏幕方向服务：实时检测设备屏幕方向变化，并更新屏幕方向状态。
    /// 实现ITickable接口，每帧调用Tick方法检测方向变化。
    /// 实现IOrientationService接口，提供方向检测服务。
    /// 在编辑器中使用宽高比判断方向，在真机上使用Screen.orientation判断。
    /// </summary>
    public class OrientationService : ITickable, IOrientationService
    {
        // 屏幕方向状态模型，用于存储和通知当前屏幕方向
        private readonly OrientationState _orientation;

        /// <summary>
        /// 构造函数：注入屏幕方向状态模型
        /// </summary>
        /// <param name="orientation">屏幕方向状态模型实例</param>
        public OrientationService(OrientationState orientation)
        {
            _orientation = orientation;
        }

        /// <summary>
        /// Zenject的每帧更新方法：检测当前屏幕方向，如果发生变化则更新状态
        /// 在编辑器中和真机上使用不同的检测逻辑
        /// </summary>
        public void Tick()
        {
            // 根据不同平台使用不同的方向检测逻辑
#if UNITY_EDITOR
            // 编辑器模式：通过屏幕宽高比判断方向
            var orientation =
                Screen.width > Screen.height ? Orientation.Landscape : Orientation.Portrait;
#else
            // 真机模式：通过Unity的Screen.orientation判断方向
            Orientation orientation =
                Screen.orientation == ScreenOrientation.LandscapeLeft
                || Screen.orientation == ScreenOrientation.LandscapeRight
                    ? Orientation.Landscape
                    : Orientation.Portrait;
#endif

            // 如果方向发生变化，则更新屏幕方向状态
            if (_orientation.State.Value != orientation)
                _orientation.State.Value = orientation;
        }
    }
}