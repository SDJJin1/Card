using System;
using TMPro;
using UnityEngine.UI;

namespace UniRx
{
    /// <summary>
    /// UniRx扩展方法：提供将Observable数据流绑定到UI组件的便捷方法。
    /// 简化了响应式编程与Unity UI组件的集成，减少样板代码。
    /// </summary>
    public static class UniRxExtensions
    {
        /// <summary>
        /// 将字符串Observable绑定到TextMeshProUGUI组件的text属性
        /// </summary>
        /// <param name="source">字符串数据流</param>
        /// <param name="text">目标TextMeshProUGUI组件</param>
        /// <returns>可用于取消订阅的IDisposable对象</returns>
        public static IDisposable SubscribeToText(
            this IObservable<string> source,
            TextMeshProUGUI text
        )
        {
            return source.SubscribeWithState(text, (x, t) => t.text = x);
        }

        /// <summary>
        /// 将任意类型Observable绑定到TextMeshProUGUI组件的text属性（使用ToString转换）
        /// </summary>
        /// <typeparam name="T">数据流类型</typeparam>
        /// <param name="source">任意类型数据流</param>
        /// <param name="text">目标TextMeshProUGUI组件</param>
        /// <returns>可用于取消订阅的IDisposable对象</returns>
        public static IDisposable SubscribeToText<T>(
            this IObservable<T> source,
            TextMeshProUGUI text
        )
        {
            return source.SubscribeWithState(text, (x, t) => t.text = x.ToString());
        }

        /// <summary>
        /// 将任意类型Observable绑定到TextMeshProUGUI组件的text属性（使用自定义选择器）
        /// </summary>
        /// <typeparam name="T">数据流类型</typeparam>
        /// <param name="source">任意类型数据流</param>
        /// <param name="text">目标TextMeshProUGUI组件</param>
        /// <param name="selector">自定义转换函数，将数据转换为字符串</param>
        /// <returns>可用于取消订阅的IDisposable对象</returns>
        public static IDisposable SubscribeToText<T>(
            this IObservable<T> source,
            TextMeshProUGUI text,
            Func<T, string> selector
        )
        {
            return source.SubscribeWithState(text, (x, t) => t.text = selector(x));
        }

        /// <summary>
        /// 将布尔值Observable绑定到Toggle组件的isOn属性
        /// </summary>
        /// <param name="source">布尔值数据流</param>
        /// <param name="toggle">目标Toggle组件</param>
        /// <returns>可用于取消订阅的IDisposable对象</returns>
        public static IDisposable SubscribeToToggle(this IObservable<bool> source, Toggle toggle)
        {
            return source.SubscribeWithState(toggle, (x, t) => t.isOn = x);
        }

        /// <summary>
        /// 将ReactiveProperty与Toggle组件进行双向绑定
        /// 实现ReactiveProperty值变化时更新Toggle，Toggle值变化时更新ReactiveProperty
        /// </summary>
        /// <param name="prop">布尔值ReactiveProperty</param>
        /// <param name="toggle">目标Toggle组件</param>
        /// <returns>组合的IDisposable对象，包含两个方向的订阅</returns>
        public static IDisposable BindTo(this IReactiveProperty<bool> prop, Toggle toggle)
        {
            // ReactiveProperty -> Toggle 的订阅
            var d1 = prop.SubscribeToToggle(toggle);
            // Toggle -> ReactiveProperty 的订阅
            var d2 = toggle
                .OnValueChangedAsObservable()
                .SubscribeWithState(prop, (x, p) => p.Value = x);
            // 创建组合的可释放对象，统一管理两个订阅
            return StableCompositeDisposable.Create(d1, d2);
        }
    }
}
