using UnityEngine;

namespace UI.Framework
{
    /// <summary>
    /// 所有 UI 面板视图的基类
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIBasePanel : MonoBehaviour
    {
        /// <summary>
        /// 面板所属的层级类型
        /// </summary>
        public UILayerType LayerType { get; protected set; } = UILayerType.Normal;

        protected CanvasGroup canvasGroup;

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        /// <summary>
        /// 面板打开时的生命周期回调
        /// </summary>
        /// <param name="args">传递的初始化参数</param>
        public virtual void OnOpen(object args)
        {
            SetVisible(true);
        }

        /// <summary>
        /// 面板关闭时的生命周期回调
        /// </summary>
        public virtual void OnClose()
        {
            SetVisible(false);
        }

        /// <summary>
        /// 面板被其他弹窗覆盖、暂停交互时的回调
        /// </summary>
        public virtual void OnPause()
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        /// <summary>
        /// 上层覆盖面板关闭、恢复交互时的回调
        /// </summary>
        public virtual void OnResume()
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        /// <summary>
        /// 控制面板显隐（利用 CanvasGroup.alpha 避免 Canvas 重构性能消耗）
        /// </summary>
        public void SetVisible(bool visible)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.blocksRaycasts = visible;
            canvasGroup.interactable = visible;
        }
    }
}
