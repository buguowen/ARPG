using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI.Framework;
using UI.Controllers;

namespace UI.Views
{
    /// <summary>
    /// 加载界面视图层（纯展示与交互转发）
    /// </summary>
    public class LoadingView : UIBasePanel
    {
        [Header("进度条 UI")]
        [SerializeField] private Slider progressBar;

        [Header("TIPS 文本 UI")]
        [SerializeField] private TextMeshProUGUI tipTitleText;
        [SerializeField] private TextMeshProUGUI tipContentText;

        [Header("背景图 UI")]
        [SerializeField] private Image backgroundImage;

        private LoadingController controller;

        protected override void Awake()
        {
            base.Awake();
            LayerType = UILayerType.Loading; // 加载层

            // 获取同物体下的控制器组件
            controller = GetComponent<LoadingController>();
            if (controller == null)
            {
                Debug.LogError("LoadingView 错误：未能在同级 GameObject 上找到 LoadingController 组件！");
            }
        }

        public override void OnOpen(object args)
        {
            base.OnOpen(args);

            // 当面板被打开时，转发场景名称给控制器，由控制器拉起加载流程
            string targetScene = args as string;
            if (string.IsNullOrEmpty(targetScene))
            {
                targetScene = "GameScene"; // 默认加载场景
            }

            if (controller != null)
            {
                controller.StartLoading(this, targetScene);
            }
        }

        /// <summary>
        /// 更新进度条数值（由 Controller 调用）
        /// </summary>
        public void UpdateProgressBar(float progress)
        {
            if (progressBar != null)
            {
                progressBar.value = progress;
            }
        }

        /// <summary>
        /// 更新 Tips 文本内容与背景图（由 Controller 调用）
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">详情描述</param>
        /// <param name="bgPath">背景图 Resources 路径</param>
        public void UpdateTip(string title, string content, string bgPath)
        {
            if (tipTitleText != null) tipTitleText.text = title;
            if (tipContentText != null) tipContentText.text = content;

            if (backgroundImage != null && !string.IsNullOrEmpty(bgPath))
            {
                Sprite bgSprite = Common.ResourceManager.Instance.Load<Sprite>(bgPath);
                if (bgSprite != null)
                {
                    backgroundImage.sprite = bgSprite;
                    backgroundImage.enabled = true;
                }
                else
                {
                    backgroundImage.enabled = false;
                }
            }
        }
    }
}
