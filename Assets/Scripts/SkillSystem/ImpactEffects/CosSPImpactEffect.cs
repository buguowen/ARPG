using ARPGDemo.Character;
using ns;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ARPGDemo.Skill
{
    ///<summary>
    ///
    ///</summary>
    public class CosSPImpactEffect : IImpactEffect
    {
        public void Excute(SkillDeployer deployer)
        {
             var status = deployer.SkillData.Owner.GetComponent<CharacterStatus>();
            status.SP -= deployer.SkillData.costSP;
        }
    }
}