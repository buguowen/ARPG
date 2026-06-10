using System;

using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// 动画事件
    ///     1.事件: 供其他类进行订阅
    ///     2.触发事件方法: 在Unity编辑器Animation面板, 设置触发帧位置
    ///</summary>
    public class AnimationEventBehaviour : MonoBehaviour
    {
        private Animator animator;

        public event Action attackHandler;
        public event Action<string> cancelAnimationHandler;

        private void Awake()
        {
            animator = GetComponentInChildren<Animator>();
        }
        public void OnAttack()
        {
            attackHandler?.Invoke();
        }

        public void OnCancelAnimation(string animName)
        {
            animator.SetBool(animName, false);
            cancelAnimationHandler?.Invoke(animName);
        }

    }
}