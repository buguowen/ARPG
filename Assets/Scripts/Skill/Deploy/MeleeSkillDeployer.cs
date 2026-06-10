using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 近战技能释放器
    ///</summary>
    public class MeleeSkillDeployer : SkillDeployer
    {
        public override void DeploySkill()
        {
            GameObject[] targets = selector.SelectTarget(_skillData, this.transform);

            foreach(ISelfImpact self in selfImpacts)
            {
                self.SelfImpact(this, _skillData, _skillData.owner);
            }

            foreach(GameObject targetGO in targets)
            {
                foreach (ITargetImpact target in targetImpacts)
                {
                    target.TargetImpact(this, _skillData, targetGO);
                }
            }

            CollectSkill();
        }
    }
}