using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 技能影响接口
    ///     1. 技能实施的效果
    ///</summary>
    public interface ISkillImpact
    {
        void ApplyImpact(SkillDeployer deployer, SkillData data, Transform[] targets);
    }
}