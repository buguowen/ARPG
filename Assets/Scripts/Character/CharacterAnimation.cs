
using InputController;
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
        private void Update()
        {
            FrameInputSnapshot snapshot = InputBroker.Instance.Snapshot;

            // 1. 状态锁判断：如果当前正在播放技能或攻击，跳过常规的 Idle/Move 检测
            if (curAnim.StartsWith("Skill") || curAnim == "Attack")
            {
                // 检查 Animator 当前实际播放的状态，如果已经回到了 Idle/Move，说明技能播放完毕，解除锁定
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.IsName("Idle") || stateInfo.IsName("Move"))
                {
                    curAnim = stateInfo.IsName("Idle") ? "Idle" : "Move";
                }
                else
                {
                    // 技能还在播放中，直接返回，不让下面的 Idle/Move 代码覆盖它
                    return;
                }
            }

            //Debug.Log(snapshot.moveDir.ToString());
            if(snapshot.moveDir.sqrMagnitude != 0)
            {
                PlayAnimation("Move");
            }
            else
            {
                PlayAnimation("Idle");
            }

            if (snapshot.simpleAttackTriggered)
            {
                PlayAnimation("Attack");
            }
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