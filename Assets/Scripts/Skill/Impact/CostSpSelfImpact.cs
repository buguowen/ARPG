using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ARPGDemo.Character;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public class CostSpSelfImpact : ISelfImpact
    {
        public void SelfImpact(SkillDeployer deployer, SkillData data, GameObject self)
        {
            CharacterStatus status = self.GetComponent<CharacterStatus>();
            status.ConsumeSp(data.costSp);
        }
    }
}