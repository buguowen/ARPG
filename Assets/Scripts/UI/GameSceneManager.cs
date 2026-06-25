using System.IO;
using UnityEngine;
using UI.Framework;
using Character;
using ARPGDemo.Character;
using UI.Views;
using UI.Controllers;
using Skill;

namespace UI
{
    /// <summary>
    /// 游戏战斗场景管理器（负责读取存档、主相机与马达双向绑定、初始化生命组件与拉起 HUD 绑定）
    /// </summary>
    public class GameSceneManager : MonoBehaviour
    {
        private Health playerHealth; // 主角生命值组件
        private string saveFilePath;

        private void Awake()
        {
            saveFilePath = Path.Combine(Application.persistentDataPath, "save.json");
        }

        private void Start()
        {
            // 1. 定位当前关卡场景中的 UIRoot 物体并初始化 UIManager
            GameObject uiRootGo = GameObject.Find("UIRoot");
            if (uiRootGo == null)
            {
                GameObject uiRootPrefab = Resources.Load<GameObject>("UI/UIRoot");
                if (uiRootPrefab != null)
                {
                    uiRootGo = Instantiate(uiRootPrefab);
                    uiRootGo.name = "UIRoot";
                }
            }

            if (uiRootGo != null)
            {
                UIManager.Instance.Init(uiRootGo.transform);
            }

            // 2. 读取存档数据
            PlayerSaveData saveData = LoadGame();

            // 3. 动态实例化主角预制体 (路径: Assets/Resources/Player.prefab)
            GameObject playerPrefab = Resources.Load<GameObject>("Player");
            if (playerPrefab != null)
            {
                GameObject playerGo = Instantiate(playerPrefab);
                playerGo.name = "Player";
                
                // 将主角摆放在原点
                playerGo.transform.position = Vector3.zero;
                playerGo.transform.rotation = Quaternion.identity;

                // 4. 获取主角身上的 Health 生命组件并初始化生命数据
                playerHealth = playerGo.GetComponent<Health>();
                if (playerHealth == null)
                {
                    playerHealth = playerGo.AddComponent<Health>();
                    Debug.LogWarning("GameSceneManager: Player 预制体上未检测到 Health 脚本，已自动动态挂载。");
                }
                playerHealth.Init(saveData.currentHP, saveData.maxHP);

                // 5. 核心：动态绑定主相机与主角移动马达的关系 (双向绑定)
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    CameraController cameraController = mainCam.GetComponent<CameraController>();
                    CharacterMotor characterMotor = playerGo.GetComponent<CharacterMotor>();

                    if (cameraController != null)
                    {
                        // 绑定相机跟随目标为主角 Transform
                        cameraController.Target = playerGo.transform;
                        Debug.Log("GameSceneManager: 成功绑定主相机跟随目标为主角！");
                    }

                    if (characterMotor != null && cameraController != null)
                    {
                        // 绑定主角移动马达的相机引用，确保 WASD 移动朝向与相机视野一致
                        characterMotor.CamController = cameraController;
                        Debug.Log("GameSceneManager: 成功绑定主角移动马达的相机参考！");
                    }
                }
                else
                {
                    Debug.LogWarning("GameSceneManager: 场景中未找到 Tag 为 MainCamera 的主相机，跳过相机绑定。");
                }

                // 6. 打开 HUD UI 面板并绑定
                HUDView hudView = UIManager.Instance.OpenPanel<HUDView>(UIConsts.GameHUDPanel);
                if (hudView != null && playerHealth != null)
                {
                    HUDController hudController = hudView.GetComponent<HUDController>();
                    if (hudController != null)
                    {
                        // 同时获取主角身上的 CharacterSkillSystem 组件，传递给 Controller
                        CharacterSkillSystem skillSystem = playerGo.GetComponent<CharacterSkillSystem>();
                        hudController.Init(playerHealth, skillSystem, hudView);
                    }
                    else
                    {
                        Debug.LogError("GameSceneManager 错误：GameHUDPanel 上找不到 HUDController 组件！");
                    }
                }
            }
            else
            {
                Debug.LogError("GameSceneManager 错误：未能在 Resources 下找到 Player 预制体，请确认其存放在 Assets/Resources/Player.prefab！");
            }
        }

        private void Update()
        {
            if (playerHealth == null) return;

            // 按 H 键：模拟受到 10 点伤害
            if (Input.GetKeyDown(KeyCode.H))
            {
                playerHealth.TakeDamage(10);
            }

            // 按 J 键：模拟恢复 15 点生命值
            if (Input.GetKeyDown(KeyCode.J))
            {
                playerHealth.Heal(15);
            }

            // 按 K 键：手动保存当前最新血量到本地磁盘
            if (Input.GetKeyDown(KeyCode.K))
            {
                SaveGame();
            }
        }

        /// <summary>
        /// 保存游戏存档到本地 JSON
        /// </summary>
        public void SaveGame()
        {
            if (playerHealth == null) return;

            PlayerSaveData saveData = new PlayerSaveData
            {
                currentHP = playerHealth.CurrentHP,
                maxHP = playerHealth.MaxHP
            };

            try
            {
                string json = JsonUtility.ToJson(saveData, true);
                File.WriteAllText(saveFilePath, json);
                Debug.Log($"<color=green>[Save] 存档保存成功！</color> 当前生命值: {saveData.currentHP}/{saveData.maxHP}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"保存存档失败: {e.Message}");
            }
        }

        /// <summary>
        /// 从本地磁盘加载游戏存档
        /// </summary>
        private PlayerSaveData LoadGame()
        {
            if (File.Exists(saveFilePath))
            {
                try
                {
                    string json = File.ReadAllText(saveFilePath);
                    PlayerSaveData loadedData = JsonUtility.FromJson<PlayerSaveData>(json);
                    if (loadedData != null)
                    {
                        Debug.Log($"<color=yellow>[Load] 成功读取本地存档！</color> 初始生命值: {loadedData.currentHP}/{loadedData.maxHP}");
                        return loadedData;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"读取存档失败，使用默认值: {e.Message}");
                }
            }

            Debug.Log("未找到本地存档文件，使用默认初始值启动。");
            return new PlayerSaveData();
        }
    }
}
