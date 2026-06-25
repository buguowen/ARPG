using ARPGDemo.Character;
using Character;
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
            Health status = data.owner.GetComponent<Health>();
            if (status == null)
            {
                Debug.Log("[释放器] Caster: null, 无法找到释放者");
                return;
            }

            Health targetHp = target.GetComponent<Health>();
            if (targetHp == null) return;

            targetHp.TakeDamage(data.config.damage);
            
        }
    }
}