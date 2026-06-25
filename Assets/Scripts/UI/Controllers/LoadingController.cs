using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UI.Framework;
using UI.Models;
using UI.Views;

namespace UI.Controllers
{
    /// <summary>
    /// 加载界面控制器层（驱动协程与业务逻辑，挂载在预制体上）
    /// </summary>
    public class LoadingController : MonoBehaviour
    {
        private LoadingModel model;
        private LoadingView view;
        private Coroutine loadRoutine;

        /// <summary>
        /// 启动异步场景加载与 Tips 切换
        /// </summary>
        /// <param name="view">绑定的 View 引用</param>
        /// <param name="sceneName">目标加载场景名称</param>
        public void StartLoading(LoadingView view, string sceneName)
        {
            this.view = view;
            
            // 1. 初始化 Model (Model 内部自读取 JSON Tips 配置)
            model = new LoadingModel();

            // 2. 初始展示第一个随机 Tip
            ShowRandomTip();

            // 3. 开启加载协程
            if (loadRoutine != null)
            {
                StopCoroutine(loadRoutine);
            }
            loadRoutine = StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private void OnDisable()
        {
            if (loadRoutine != null)
            {
                StopCoroutine(loadRoutine);
                loadRoutine = null;
            }
        }

        /// <summary>
        /// 场景异步加载控制协程
        /// </summary>
        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            float tipTimer = 0f;
            float tipInterval = 3.0f; // 3 秒随机换一次 Tip
            float visualProgress = 0f;

            // 检查目标场景是否在 Build Settings 中
            bool sceneInBuild = false;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (name == sceneName)
                {
                    sceneInBuild = true;
                    break;
                }
            }

            if (sceneInBuild)
            {
                // 开启异步场景加载
                AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
                op.allowSceneActivation = false;

                // 1. 加载阶段：实际加载中，平滑滑动到 90%
                while (op.progress < 0.9f)
                {
                    float targetProgress = op.progress / 0.9f * 0.9f; // 目标进度限制在 0.9 封顶
                    // 用 MoveTowards 使得进度条平滑增长，每秒最多涨 80%
                    visualProgress = Mathf.MoveTowards(visualProgress, targetProgress, Time.deltaTime * 0.8f);
                    view.UpdateProgressBar(visualProgress);

                    // 定时切换 Tips
                    tipTimer += Time.deltaTime;
                    if (tipTimer >= tipInterval)
                    {
                        tipTimer = 0f;
                        ShowRandomTip();
                    }
                    yield return null;
                }

                // 2. 缓冲/收尾阶段：强制让进度条从 90% 慢速爬升到 100%（每秒涨 10%，需要 1 秒）
                while (visualProgress < 1.0f)
                {
                    visualProgress = Mathf.MoveTowards(visualProgress, 1.0f, Time.deltaTime * 0.1f);
                    view.UpdateProgressBar(visualProgress);

                    tipTimer += Time.deltaTime;
                    if (tipTimer >= tipInterval)
                    {
                        tipTimer = 0f;
                        ShowRandomTip();
                    }
                    yield return null;
                }

                // 3. 进度条满 100%，等待 0.2 秒后激活场景
                yield return new WaitForSeconds(0.2f);
                op.allowSceneActivation = true;

                // 等待场景彻底激活并完成转换
                while (!op.isDone)
                {
                    yield return null;
                }
            }
            else
            {
                // 模拟加载模式 (防止由于没有关卡场景而卡死，方便 Demo 测试)
                while (visualProgress < 1.0f)
                {
                    // 模拟从 0% 加载到 90% 较快，90% 到 100% 慢速爬行
                    if (visualProgress < 0.9f)
                    {
                        visualProgress += Time.deltaTime * 0.5f; // 前期较快
                    }
                    else
                    {
                        visualProgress += Time.deltaTime * 0.1f; // 后期缓慢爬行（1 秒内爬完最后 10%）
                    }

                    view.UpdateProgressBar(Mathf.Min(visualProgress, 1.0f));

                    // 定时切换 Tips
                    tipTimer += Time.deltaTime;
                    if (tipTimer >= tipInterval)
                    {
                        tipTimer = 0f;
                        ShowRandomTip();
                    }
                    yield return null;
                }
                yield return new WaitForSeconds(0.3f);
            }

            // 4. 加载完成，关闭 Loading 界面
            UIManager.Instance.ClosePanel(UIConsts.LoadingPanel);

            // 5. 打开游戏内 HUD 面板 (我们之后实现)
            // UIManager.Instance.OpenPanel<UIBasePanel>(UIConsts.GameHUDPanel);

            Debug.Log("加载场景完成！已由 LoadingController 触发 UIManager 关闭加载界面。");
        }

        /// <summary>
        /// 随机获取并显示一条 Tip
        /// </summary>
        private void ShowRandomTip()
        {
            if (model != null && view != null)
            {
                LoadingTip tip = model.GetRandomTip();
                if (tip != null)
                {
                    view.UpdateTip(tip.tipsTitle, tip.tipsContent, tip.bgImagePath);
                }
            }
        }
    }
}
