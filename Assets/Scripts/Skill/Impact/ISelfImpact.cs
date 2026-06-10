using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public interface ISelfImpact
    {
        void SelfImpact(SkillDeployer deployer, SkillData data, GameObject slef);
    }   
}