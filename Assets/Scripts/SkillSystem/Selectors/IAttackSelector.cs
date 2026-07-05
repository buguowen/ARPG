using ARPGDemo.Skill;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public interface IAttackSelector
    {
        public Transform[] SelectTarget(SkillData skillData, Transform skillTF);
    }
}