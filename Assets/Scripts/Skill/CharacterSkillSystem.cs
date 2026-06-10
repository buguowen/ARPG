using Character;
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

        private CharacterStatus status;
        private CharacterAnimation chAnim;

        private Dictionary<int, float> skillCoolDowns = new Dictionary<int, float>();
        private SkillData currentSkill;
        private void Awake()
        {
            status = GetComponent<CharacterStatus>();
            chAnim = GetComponent<CharacterAnimation>();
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

            // 3. sp检验
            PlayerStatus player = status as PlayerStatus;
            if(player != null)
            {
                if (player.Sp < currentSkill.costSp) return false;
                player.ConsumeSp(currentSkill.costSp);
            }

            // 4. 释放技能
            skillCoolDowns[id] = Time.time;
            chAnim.PlayAnimation(currentSkill.animName);

            return true;
        }
        public void GenerateSkill()
        {
            GameObject hitfxGo = null;
            if (currentSkill.hitFxPrefab!=null)
            {
                hitfxGo = Instantiate(currentSkill.hitFxPrefab);
            }
            if(hitfxGo == null)
            {
                Debug.Log("[生成技能预制体] 无法找到 null");
                return;
            }

            SkillDeployer deployer = hitfxGo.GetComponent<SkillDeployer>();
            deployer.InitData(status, currentSkill);
            deployer.DeploySkill();
        }
    }
}