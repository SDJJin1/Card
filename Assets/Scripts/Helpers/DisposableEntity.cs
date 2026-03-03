using System;
using UniRx;

namespace Solitaire.Helpers
{
    /// <summary>
    /// 可释放实体：提供统一管理多个IDisposable对象的功能。
    /// 用于集中管理ReactiveProperty、Observable订阅等需要释放的资源。
    /// 继承自IDisposable，确保在对象销毁时清理所有托管资源。
    /// </summary>
    public class DisposableEntity : IDisposable
    {
        // 复合可释放对象，用于集中管理多个IDisposable对象
        private readonly CompositeDisposable _disposables = new();

        /// <summary>
        /// 释放所有托管的可释放资源
        /// </summary>
        public void Dispose()
        {
            _disposables.Dispose();
        }

        /// <summary>
        /// 析构函数：作为安全网，确保资源在对象销毁时被释放
        /// </summary>
        ~DisposableEntity()
        {
            Dispose();
        }

        /// <summary>
        /// 添加一个可释放对象到管理列表中
        /// </summary>
        /// <param name="item">要添加的可释放对象</param>
        public void AddDisposable(IDisposable item)
        {
            _disposables.Add(item);
        }
    }

    /// <summary>
    /// 可释放对象扩展方法：提供便捷语法将可释放对象添加到DisposableEntity中
    /// </summary>
    public static class DisposableExtensions
    {
        /// <summary>
        /// 将可释放对象添加到指定的DisposableEntity中进行统一管理
        /// 返回原对象以便链式调用
        /// </summary>
        /// <typeparam name="T">可释放对象的类型</typeparam>
        /// <param name="disposable">要添加的可释放对象</param>
        /// <param name="entity">目标DisposableEntity</param>
        /// <returns>原可释放对象</returns>
        public static T AddTo<T>(this T disposable, DisposableEntity entity)
            where T : IDisposable
        {
            entity.AddDisposable(disposable);
            return disposable;
        }
    }
}
