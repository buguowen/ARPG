using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public interface ITargetImpact
    {
        void TargetImpact(SkillDeployer deployer, SkillData data, GameObject target);
    }
}