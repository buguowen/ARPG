using Character;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// [效果] 伤害
    ///</summary>
    public class DamageSkillImpact : ISkillImpact
    {
        public void ApplyImpact(SkillDeployer deployer, SkillData data, Transform[] targets)
        {
            CharacterStatus status = deployer.Caster;
            if(status == null)
            {
                Debug.Log("[释放器] Caster: null, 无法找到释放者");
                return;
            }

            foreach(Transform target in targets)
            {
                CharacterStatus targetStatus = target.GetComponent<CharacterStatus>();
                if (targetStatus == null) continue;

                targetStatus.TakeDamage((int)(status.BaseAttack * data.attackRatio));
                
            }
        }
    }
}