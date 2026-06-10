using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    ///<summary>
    /// 角色动画类
    ///     1.存储animator
    ///     2.提供接口
    ///</summary>
    
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimation : MonoBehaviour
    {
        private Animator animator;

        private string curAnim;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void PlayAnimation(string animName)
        {
            if (animName == curAnim) return;

            animator.CrossFade(animName, 0.1f);
            curAnim = animName;
        }
    }
}