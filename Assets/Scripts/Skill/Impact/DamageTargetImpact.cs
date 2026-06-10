using ARPGDemo.Character;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// [效果] 伤害
    ///</summary>
    public class DamageTargetImpact : ITargetImpact
    {
        public void TargetImpact(SkillDeployer deployer, SkillData data, GameObject target)
        {
            CharacterStatus status = data.owner.GetComponent<CharacterStatus>();
            if (status == null)
            {
                Debug.Log("[释放器] Caster: null, 无法找到释放者");
                return;
            }

            CharacterStatus targetStatus = target.GetComponent<CharacterStatus>();
            if (targetStatus == null) return;

            targetStatus.OnDamage((int)(status.BaseAttack * data.attackRatio));
            
        }
    }
}