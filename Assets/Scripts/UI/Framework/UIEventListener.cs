using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace XX.UGUI.Framework
{
    ///<summary>
    ///UI事件监听类 
    ///</summary>
    
    //2.定义委托数据类型
    public delegate void PointerEventHandler(PointerEventData eventData);

    public class UIEventListener : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
    {
        //3.声明事件
        public PointerEventHandler PointerClick;
        public PointerEventHandler PointerDown;
        public PointerEventHandler PointerUp;

        public static UIEventListener GetListener(Transform tf)
        {   //有就给 没有就创建
            UIEventListener uiEvent =  tf.GetComponent<UIEventListener>();
            if(uiEvent == null) uiEvent = tf.AddComponent<UIEventListener>();
            return uiEvent;
        }

        //1.继承接口
        //EventTrigger
        public void OnPointerClick(PointerEventData eventData)
        {
            //4.引发事件
           if(PointerClick != null) PointerClick(eventData);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (PointerDown != null) PointerDown(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (PointerUp != null) PointerUp(eventData);
        }
    }
}