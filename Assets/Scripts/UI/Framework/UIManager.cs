using System.Collections.Generic;
using UnityEngine;
using Common;

namespace UI.Framework
{
    /// <summary>
    /// UI 系统核心管理单例（加入了切场景防残留安全判定）
    /// </summary>
    public class UIManager : MonoSingleton<UIManager>
    {
        private readonly Dictionary<UILayerType, Transform> layers = new Dictionary<UILayerType, Transform>();
        private readonly Dictionary<string, UIBasePanel> panelCache = new Dictionary<string, UIBasePanel>();
        private readonly Stack<UIBasePanel> popupStack = new Stack<UIBasePanel>();

        /// <summary>
        /// 判定 UIManager 是否已经绑定了有效的场景 UI 层级
        /// </summary>
        public bool IsInitialized { get; private set; } = false;

        /// <summary>
        /// 初始化 UIManager，绑定当前场景的 UIRoot
        /// </summary>
        public void Init(Transform uiRoot)
        {
            layers[UILayerType.Background] = uiRoot.Find("MainCanvas/Layer_Background");
            layers[UILayerType.Normal] = uiRoot.Find("MainCanvas/Layer_Normal");
            layers[UILayerType.PopUp] = uiRoot.Find("MainCanvas/Layer_PopUp");
            layers[UILayerType.Tip] = uiRoot.Find("MainCanvas/Layer_Tip");
            layers[UILayerType.Loading] = uiRoot.Find("MainCanvas/Layer_Loading");

            foreach (var kvp in layers)
            {
                if (kvp.Value == null)
                {
                    Debug.LogError($"UIManager 初始化错误：未能找到层级节点 MainCanvas/Layer_{kvp.Key}");
                }
            }

            IsInitialized = true;
            Debug.Log($"UIManager 成功初始化/重定向至新的 UI 根节点: {uiRoot.name}");
        }

        /// <summary>
        /// 打开面板
        /// </summary>
        public T OpenPanel<T>(string path, object args = null) where T : UIBasePanel
        {
            if (panelCache.TryGetValue(path, out UIBasePanel cachedPanel))
            {
                // ⚠️ 安全修复：检查缓存的面板是否在切换场景时已经被 Unity 自动销毁了
                if (cachedPanel != null)
                {
                    cachedPanel.transform.SetAsLastSibling();
                    
                    if (cachedPanel.LayerType == UILayerType.PopUp)
                    {
                        if (popupStack.Count > 0 && popupStack.Peek() != cachedPanel)
                        {
                            popupStack.Peek().OnPause();
                        }
                        if (!popupStack.Contains(cachedPanel))
                        {
                            popupStack.Push(cachedPanel);
                        }
                    }
                    
                    cachedPanel.OnOpen(args);
                    return cachedPanel as T;
                }
                else
                {
                    // 已经被销毁了，从缓存字典中移除，继续向下重新生成
                    panelCache.Remove(path);
                }
            }

            GameObject prefab = ResourceManager.Instance.Load<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"UIManager 打开面板失败：找不到路径为 {path} 的预制体");
                return null;
            }

            GameObject panelGo = Instantiate(prefab);
            T panel = panelGo.GetComponent<T>();
            if (panel == null)
            {
                Debug.LogError($"UIManager 打开面板失败：实例化的物体不含有 {typeof(T).Name} 脚本");
                Destroy(panelGo);
                return null;
            }

            // 挂载到当前场景对应的 Canvas 层级节点下
            if (layers.TryGetValue(panel.LayerType, out Transform parentTransform) && parentTransform != null)
            {
                panelGo.transform.SetParent(parentTransform, false);
            }
            else
            {
                Debug.LogError($"UIManager 打开面板失败：无法挂载，层级节点 {panel.LayerType} 为空或已被销毁。请确保在新场景启动时调用了 UIManager.Instance.Init()");
                Destroy(panelGo);
                return null;
            }

            panelCache[path] = panel;

            if (panel.LayerType == UILayerType.PopUp)
            {
                if (popupStack.Count > 0)
                {
                    popupStack.Peek().OnPause();
                }
                popupStack.Push(panel);
            }

            panel.OnOpen(args);
            return panel;
        }

        /// <summary>
        /// 关闭面板
        /// </summary>
        public void ClosePanel(string path)
        {
            if (panelCache.TryGetValue(path, out UIBasePanel panel) && panel != null)
            {
                panel.OnClose();

                if (panel.LayerType == UILayerType.PopUp && popupStack.Count > 0)
                {
                    if (popupStack.Peek() == panel)
                    {
                        popupStack.Pop();
                        if (popupStack.Count > 0)
                        {
                            popupStack.Peek().OnResume();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 清理缓存中的所有面板并销毁
        /// </summary>
        public void ClearAllCache()
        {
            popupStack.Clear();
            foreach (var panel in panelCache.Values)
            {
                if (panel != null)
                {
                    Destroy(panel.gameObject);
                }
            }
            panelCache.Clear();
        }
    }
}
