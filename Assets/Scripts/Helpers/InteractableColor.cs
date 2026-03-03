using UnityEngine;
using UnityEngine.UI;

namespace Solitaire.Helpers
{
    /// <summary>
    /// 交互状态颜色控制：根据Selectable组件的交互状态动态调整Image的透明度。
    /// 当组件不可交互时，将Image的透明度降低至半透明（50%）状态。
    /// 使用Update每帧检测交互状态变化，适用于需要视觉反馈的UI元素。
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class InteractableColor : MonoBehaviour
    {
        // 要调整透明度的Image组件
        [SerializeField]
        private Image _image;
        
        // 标记当前是否为正常（可交互）状态
        private bool _isNormal = true;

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
        /// Update生命周期：每帧检测Selectable组件的交互状态变化
        /// 当状态发生变化时，调整Image的透明度
        /// </summary>
        private void Update()
        {
            // 获取当前Selectable组件的交互状态
            var isInteractable = _selectable.IsInteractable();

            // 状态从不可交互变为可交互：恢复Image为不透明
            if (isInteractable && !_isNormal)
            {
                ChangeAlpha(1f);
                _isNormal = true;
            }
            // 状态从可交互变为不可交互：将Image设置为半透明
            else if (!isInteractable && _isNormal)
            {
                ChangeAlpha(0.5f);
                _isNormal = false;
            }
        }

        /// <summary>
        /// 调整Image的透明度
        /// </summary>
        /// <param name="alpha">目标透明度值（0-1）</param>
        private void ChangeAlpha(float alpha)
        {
            var color = _image.color;
            color.a = alpha;
            _image.color = color;
        }
    }
}
