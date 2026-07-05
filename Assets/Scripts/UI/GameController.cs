using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XX.UGUI.Framework;

namespace XX.UGUI
{
    ///<summary>
    ///
    ///</summary>
    public class GameController : MonoSingleton<GameController>
    {
        /// <summary>
        /// ///在方法上面打三个‘/’自动生成
        /// </summary>
        
        //游戏开始前
        private void Start()
        {
            //显示UI主窗口
            UIManager.Instance.GetWindow<UIMainWindow>().SetVisible(true);
        }

        //游戏开始
        public void GameStart()
        {
            UIManager.Instance.GetWindow<UIMainWindow>().SetVisible(false);
        }

        //游戏结束

        //游戏暂停
    }
}