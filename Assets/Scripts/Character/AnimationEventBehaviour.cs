using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    ///<summary>
    /// 动画事件
    ///     1.事件: 供其他类进行订阅
    ///     2.触发事件方法: 在Unity编辑器Animation面板, 设置触发帧位置
    ///</summary>
    public class AnimationEventBehaviour : MonoBehaviour
    {
        public event Action attackHandler;
        public event Action cancelAnimationHandler;

        public void OnAttack()
        {
            attackHandler?.Invoke();
        }

        public void OnCancelAnimation()
        {
            cancelAnimationHandler?.Invoke();
        }

    }
}