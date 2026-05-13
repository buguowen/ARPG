using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WorldSave
{
    /// <summary>
    /// 1. ≥°æ∞º”‘ÿ
    /// </summary>
    public class WorldSaveManager : MonoBehaviour
    {
        private static WorldSaveManager instance;

        public static WorldSaveManager Instance
        {
            get
            {
                if(instance == null)
                {
                    GameObject go = new GameObject("WorldSaveManager");
                    instance = go.AddComponent<WorldSaveManager>();
                    DontDestroyOnLoad(go);
                }

                return instance;
            }
        }

        private void Awake()
        {
            if (instance == null) { instance = this; }
            DontDestroyOnLoad(this);
        }

        public void LoadScene(int index)
        {
            SceneManager.LoadSceneAsync(index);
        }
    }
}