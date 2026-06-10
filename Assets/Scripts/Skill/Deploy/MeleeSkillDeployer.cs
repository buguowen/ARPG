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
            Type selectorType = Type.GetType(skillData.selectorName);
            if(selectorType == null)
            {
                Debug.Log($"[配置表] 找不到选择器类型:{skillData.selectorName}");
                return;
            }
            ISkillSelector selector  = Activator.CreateInstance(selectorType) as ISkillSelector;
            Transform[] targets = selector.SelectTarget(skillData, this.transform);

            foreach(string impactName in skillData.impactNames)
            {
                Type impactType = Type.GetType(impactName);
                if(impactType == null)
                {
                    Debug.Log($"[配置表] 找不到效果类型:{skillData.selectorName}");
                    return;
                }
                ISkillImpact impact = Activator.CreateInstance(impactType) as ISkillImpact;
                impact.ApplyImpact(this, skillData, targets);
            }

            Debug.Log("[启动释放器完成] 目标范围 | 应用效果");
        }
    }
}