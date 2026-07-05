using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XX.UGUI.Framework
{
    ///<summary>
    ///Ui管理器：管理{记录/隐藏}所有窗口，提供查找窗口方法
    ///</summary>
    public class UIManager : MonoSingleton<UIManager>
    {
        //定义字典 string UIManager
        private Dictionary<string,UIWindow> uiWindowDic;
        //初始化字典 获取组件
        public override void init()
        {
            base.init();
            uiWindowDic = new Dictionary<string,UIWindow>();   //{忘new字典
            UIWindow[] windows = GetComponentsInChildren<UIWindow>();
            for (int i = 0; i < windows.Length; i++)
            {
                
                windows[i].SetVisible(false);
                AddWindow(windows[i]);
            }
        }
        //方法
        //添加 画布 {字典内动态加数据}
        public void AddWindow(UIWindow window)
        {
            uiWindowDic.Add(window.GetType().Name, window);
        }

        //查找窗口
        public T GetWindow<T>() where T :class
        {
            return uiWindowDic[typeof(T).Name] as T;
        }

    }
}