using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XX.UGUI.Framework
{
    ///<summary>
    ///UI窗口基类：定义所有窗口共有成员，设置显隐
    ///</summary>
    public class UIWindow : MonoBehaviour
    {
        //定义
        private CanvasGroup canvasGroups;
        private Dictionary<string,UIEventListener> uiEventDic;  //缓存UI事件监听器

        //获取
        private void Awake()
        {
            canvasGroups = GetComponent<CanvasGroup>();
            uiEventDic = new Dictionary<string,UIEventListener>();
        }

        public UIEventListener GetUIEventListener(string name)
        {
            if (!uiEventDic.ContainsKey(name))  //字典内没有，找到加上
            {
                Transform tf = transform.FindChildByName(name); 
                UIEventListener uiEvent = UIEventListener.GetListener(tf);
                uiEventDic.Add(name, uiEvent);
            }
           return uiEventDic[name];
        }


        //提供 隐藏/显示 方法  {延时执行}
        //默认delayTime=0，看似“立即”执行，因为协程，所以还是延迟一帧
        public void SetVisible(bool state, float delayTime=0)
        {

            StartCoroutine(SetVisibleDelay(state, delayTime));  //{忘开启协程
        }
        private IEnumerator SetVisibleDelay(bool state, float delayTime)
        {
            
            yield return new WaitForSeconds(delayTime);
            canvasGroups.alpha = state ? 1 : 0;
        }


    }
}