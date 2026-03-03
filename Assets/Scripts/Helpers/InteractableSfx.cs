using Solitaire.Models;
using Solitaire.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Solitaire.Helpers
{
    /// <summary>
    /// 交互音效控制器：为Selectable UI元素添加点击释放时的音效反馈。
    /// 实现IPointerUpHandler接口，仅在元素可交互时播放点击音效。
    /// 通过Zenject依赖注入音频服务，实现与游戏音频系统的解耦。
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class InteractableSfx : MonoBehaviour, IPointerUpHandler
    {
        // 依赖注入：音频服务，用于播放UI交互音效
        [Inject]
        private readonly IAudioService _audioService;

        // 关联的Selectable组件（如Button、Toggle等）
        private Selectable _selectable;

        /// <summary>
        /// Awake生命周期：在脚本初始化时获取Selectable组件引用
        /// </summary>
        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
        }

        /// <summary>
        /// 处理指针释放事件（点击释放时触发）
        /// 仅在Selectable组件可交互时播放点击音效
        /// </summary>
        /// <param name="eventData">指针事件数据</param>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_selectable.IsInteractable())
                _audioService.PlaySfx(Audio.SfxClick, 1.0f);
        }
    }
}
