using ARPGDemo.Character;
using Common;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 角色技能系统
    ///     1. 挂载对象: 角色游戏对象
    ///     2. 存储技能: 角色拥有的技能列表
    ///     3. 提供接口: 释放技能
    ///</summary>
    public class CharacterSkillSystem : MonoBehaviour
    {
        [SerializeField] private SkillData[] skills;

        private CharacterAnimation chAnim;
        private AnimationEventBehaviour animEventBehaviour;

        private Dictionary<int, float> skillCoolDowns = new Dictionary<int, float>();
        private SkillData currentSkill;
        private void Awake()
        {
            chAnim = GetComponentInChildren<CharacterAnimation>();
            animEventBehaviour = GetComponentInChildren<AnimationEventBehaviour>();
        }
        private void OnEnable()
        {
            animEventBehaviour.attackHandler += GenerateSkill;
        }
        private void OnDisable()
        {
            animEventBehaviour.attackHandler -= GenerateSkill;
        }
        public bool UseSkill(int id)
        {
            // 1. 存在检验
            currentSkill = null;
            foreach (SkillData skill in skills)
            {
                if (skill.id == id)
                {
                    currentSkill = skill;
                    break;
                }
            }
            if (currentSkill == null)
            {
                Debug.Log($"[UseSkill] 无法找到技能ID");
                return false;
            } 

            // 2. 冷却时间检验
            if(skillCoolDowns.ContainsKey(id))
            {
                if (Time.time < skillCoolDowns[id] + currentSkill.coolTime) 
                    return false;
            }

            // 3. 动画
            skillCoolDowns[id] = Time.time;
            chAnim.PlayAnimation(currentSkill.animName);

            return true;
        }
        public void GenerateSkill()
        {
            GameObject hitfxGo = null;
            if (currentSkill.hitFxPrefab!=null)
            {
                Debug.Log("[开始生成技能预制体]");
                hitfxGo = GameObjectPool.Instance.CreateGameObject(
                    currentSkill.prefabName,
                    currentSkill.skillPrefab,
                    transform.position,
                    transform.rotation
                );
                Debug.Log("[生成预制体成功]");
            }
            if(hitfxGo == null)
            {
                Debug.Log("[生成技能预制体] 无法找到 null");
                return;
            }

            Debug.Log("[正在释放技能]");
            SkillDeployer deployer = hitfxGo.GetComponent<SkillDeployer>();
            currentSkill.owner = this.gameObject;
            deployer.SkillData = currentSkill;
            deployer.DeploySkill();
            Debug.Log("[释放技能完成]");
        }
    }
}