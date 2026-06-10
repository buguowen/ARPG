
using UnityEngine;

namespace ARPGDemo.Character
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

        private string curAnim = "Idle";    //防止第一次调用PlayAnimation, SetBool(null, false): null报错

        private void Awake()
        {
            animator = GetComponentInChildren<Animator>();
        }

        public void PlayAnimation(string animName)
        {
            if (animName == curAnim) return;

            animator.SetBool(curAnim, false);
            curAnim = animName;
            animator.SetBool(curAnim, true);
        }
    }
}