using UnityEngine;
using UI.Framework;
using UI.Views;

namespace UI
{
    /// <summary>
    /// UI 演示场景控制器（游戏启动入口）
    /// </summary>
    public class UIDemoSceneController : MonoBehaviour
    {
        [Header("UI 根节点")]
        [SerializeField] private Transform uiRoot; // 拖入场景中的 UIRoot 预制体/物体

        private void Awake()
        {
            if (uiRoot == null)
            {
                // 自动尝试寻找场景中的 UIRoot 物体
                GameObject rootGo = GameObject.Find("UIRoot");
                if (rootGo != null)
                {
                    uiRoot = rootGo.transform;
                }
                else
                {
                    Debug.LogError("UIDemoSceneController 错误：未能在场景中找到 UIRoot，请手动拖拽关联！");
                    return;
                }
            }

            // 1. 初始化 UIManager 并绑定场景 Canvas 各层级节点
            UIManager.Instance.Init(uiRoot);
        }

        private void Start()
        {
            // 2. 游戏启动，加载并打开开始界面面板
            // 注意：StartMenuPanel 预制体应放置于 Assets/Resources/UI/Panels/StartMenuPanel.prefab
            UIManager.Instance.OpenPanel<StartMenuPanel>(UIConsts.StartMenuPanel);
        }
    }
}
