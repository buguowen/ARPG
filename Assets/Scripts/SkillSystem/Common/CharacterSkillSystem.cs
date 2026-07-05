using ARPGDemo.Character;
using Common;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


namespace ARPGDemo.Skill
{
    ///<summary>
    ///技能系统类
    ///</summary>
    [RequireComponent(typeof(CharacterSkillManager))]
    public class CharacterSkillSystem : MonoBehaviour
    {
        private CharacterSkillManager skillManager;
        private Animator animator;
        private CharacterStatus chStatus;

        private void Awake()
        {
            skillManager = GetComponent<CharacterSkillManager>();
            animator = GetComponentInChildren<Animator>();
            chStatus = GetComponent<CharacterStatus>();
            GetComponentInChildren<AnimationEventBehaviour>().attackHandler += DeployerSkill();
        }

        private AnimationEventBehaviour.AttackHandler DeployerSkill()
        {
            //播到一定帧 - 生成技能（前摇）
            return () => { skillManager.GenerateSkill(skillData); };
        }

        private SkillData skillData;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="skillID"></param>
        public void AttackUseSkill(int skillID)
        {
            if (isAttacking()) return;
            //获取
            skillData = skillManager.PrepareSkill(skillID);
            //播放动画 -- 动画一定帧数 -> 生成技能（生成预制件，执行释放器，销毁，冷却）
            if(skillData != null) 
                animator.SetBool(skillData.animationName, true);

            //如果单攻
            //if (skillData.attackType != SkillAttackType.Single) return;
            //--查找
            //Transform targetTF = SelectTarget();
            //--朝向
            //transform.LookAt(targetTF.position);
            //--选中
            //SetSelectActiveFX(false);
            //selectTF = targetTF;
            //SetSelectActiveFX(true);

        }
        private Transform selectTF;
        private void SetSelectActiveFX(bool state)
        {
            if (selectTF == null) return;
            var selected = selectTF.GetComponent<CharacterSelected>();
            if (selected) selected.SetSelectedActive(state);

        }
        private Transform SelectTarget()
        {
            Transform[] target =  new ArcAttackSelector().SelectTarget(skillData, transform);
            return target.Length != 0 ? target[0] : null;
        }
        public void UseRandomSkill()
        {
            // able   randowm
            var skills = skillManager.skillArray.FindAll(s => skillManager.PrepareSkill(s.skillID) != null);
            if (skills.Length == 0) return;
            int random = Random.Range(0, skills.Length);
            AttackUseSkill(skills[random].skillID);
        }

        private bool isAttacking()
        {
            return animator.GetBool(chStatus.animParams.attack01) ||
                animator.GetBool(chStatus.animParams.attack02) ||
                animator.GetBool(chStatus.animParams.attack03);
        }
    }
}