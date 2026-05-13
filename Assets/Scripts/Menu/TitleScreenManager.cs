using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;
using WorldSave;

namespace TitleScreen
{
    public class TitleScreenManager : MonoBehaviour
    {
        public bool isClient;
        public Button startBtn;

        private void OnEnable()
        {
            startBtn.onClick.AddListener(OnStartClick);
        }

        private void OnStartClick()
        {
            if (isClient)
            {
                NetworkManager.Singleton.StartClient();
            }
            else
            {
                NetworkManager.Singleton.StartHost();
            }
            WorldSaveManager.Instance.LoadScene(1);
        }
    }
}