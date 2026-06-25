using UnityEngine;
using UnityEngine.UI;
using UI.Framework;

namespace UI.Views
{
    /// <summary>
    /// 游戏开始界面（单脚本实现）
    /// </summary>
    public class StartMenuPanel : UIBasePanel
    {
        [Header("菜单按钮")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button loadGameButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("选中框/光标")]
        //[SerializeField] private GameObject[] selectionIndicators; // 与按钮一一对应的选中标记

        private Button[] menuButtons;
        private int selectedIndex = 0;

        protected override void Awake()
        {
            base.Awake();
            LayerType = UILayerType.Normal;

            // 整合按钮数组，方便通过索引进行键盘导航
            menuButtons = new Button[] { continueButton, loadGameButton, newGameButton, settingsButton, quitButton };
        }

        private void Start()
        {
            // 1. 绑定按钮点击事件回调
            continueButton.onClick.AddListener(OnContinueClicked);
            loadGameButton.onClick.AddListener(OnLoadGameClicked);
            newGameButton.onClick.AddListener(OnNewGameClicked);
            settingsButton.onClick.AddListener(OnSettingsClicked);
            quitButton.onClick.AddListener(OnQuitClicked);

            // 2. 初始化默认选中第一个
            //UpdateSelectionVisuals();
        }

        private void Update()
        {
            // 只有当面板处于激活可交互状态时，才响应键盘导航
            if (canvasGroup == null || !canvasGroup.interactable || canvasGroup.alpha < 0.9f) return;

            // 捕获键盘 W/S 或 上/下方向键切换选中项
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                NavigateSelection(-1);
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                NavigateSelection(1);
            }

            // 按回车键或空格键触发当前选中的按钮
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                if (selectedIndex >= 0 && selectedIndex < menuButtons.Length)
                {
                    menuButtons[selectedIndex].onClick.Invoke();
                }
            }
        }

        private void NavigateSelection(int direction)
        {
            int newIndex = selectedIndex + direction;
            if (newIndex >= 0 && newIndex < menuButtons.Length)
            {
                selectedIndex = newIndex;
                //UpdateSelectionVisuals();
                // 可在这里播放按钮选中的音效
            }
        }

        //private void UpdateSelectionVisuals()
        //{
        //    for (int i = 0; i < menuButtons.Length; i++)
        //    {
        //        // 激活当前选中按钮的水墨高亮边框，关闭其他的
        //        if (selectionIndicators != null && i < selectionIndicators.Length && selectionIndicators[i] != null)
        //        {
        //            selectionIndicators[i].SetActive(i == selectedIndex);
        //        }
        //    }
        //}

        #region 按钮事件回调

        private void OnContinueClicked()
        {
            // 播放点击音效...
            
            // 1. 关闭开始界面自己
            UIManager.Instance.ClosePanel(UIConsts.StartMenuPanel);

            // 2. 打开加载界面，并传递需要加载的目标场景名称（例如 "GameScene"）
            UIManager.Instance.OpenPanel<UIBasePanel>(UIConsts.LoadingPanel, "GameScene");
        }

        private void OnLoadGameClicked()
        {
            Debug.Log("点击了 LOAD GAME");
        }

        private void OnNewGameClicked()
        {
            Debug.Log("点击了 NEW GAME");
        }

        private void OnSettingsClicked()
        {
            Debug.Log("点击了 SETTINGS");
        }

        private void OnQuitClicked()
        {
            Debug.Log("点击了 QUIT GAME");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        #endregion
    }
}
