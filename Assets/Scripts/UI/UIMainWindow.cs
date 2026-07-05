using Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XX.UGUI.Framework;

namespace XX.UGUI
{
    ///<summary>
    ///UI主窗口
    ///</summary>
    public class UIMainWindow : UIWindow
    {
        //1.注册事件
        private void Start()
        {
            //问题1：获取交互元素{未知路径，名字查找} - TransformHelper - 扩展方法
            //transform.Find("ButtonGameStart").GetComponent<Button>().onClick.AddListener(GameStartButtonClick);
            //TransformHelper.FindChildByName(transform, "ButtonGameStart").GetComponent<Button>().onClick.AddListener(GameStartButtonClick);
            //transform.FindChildByName("ButtonGameStart").GetComponent<Button>().onClick.AddListener(GameStartButtonClick);
            
            //问题2： 没有参数 - 定义UI事件监听器 提供UGUI事件
            //transform.FindChildByName("ButtonGameStart").GetComponent<UIEventListener>().PointerClick += OnPointerClick;

            //问题3：多次查找UI监听器 - 封装到父类
            // UIWindow{GetUIEventListener()} - UIEventListener不存在 -有就给，没就有创建- UIEventListener{GetListener}
            GetUIEventListener("ButtonGameStart").PointerClick += OnPointerClick;
        }

        private void OnPointerClick(PointerEventData eventData)
        {
            print(eventData.clickCount + eventData.pointerPress.name);

            GameController.Instance.GameStart();
        }

        //2.方法
        private void GameStartButtonClick()
        {
            GameController.Instance.GameStart();
        }
        
    }
}