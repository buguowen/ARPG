using ARPGDemo.Character;
using ns;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using Common;
using System.Linq;

namespace ARPGDemo.Skill
{
    ///<summary>
    ///
    ///</summary>
    public class ArcAttackSelector : IAttackSelector
    {
        public Transform[] SelectTarget(SkillData skillData, Transform skillTF)
        {
            
            //·ûºÏ±êÇ©
            List<Transform> targets = new List<Transform>();
            for (int i = 0; i < skillData.attackTargetTags.Length; i++)
            {
                GameObject[] tempGOArray = GameObject.FindGameObjectsWithTag(skillData.attackTargetTags[i]);
                targets.AddRange(tempGOArray.Select(t => t.transform));     //???

            }

            //·ûºÏ¹¥»÷·¶Î§ ¾àÀë ½Ç¶È
            targets = targets.FindAll(p => 
                Vector3.Distance(p.position,skillTF.position) <= skillData.attackDistance && 
                Vector3.Angle(skillTF.forward,p.position-skillTF.position) <= skillData.attackAngle
            );

            //»îµÄ
            targets = targets.FindAll(p => p.GetComponent<CharacterStatus>().Hp > 0);
            if (targets.Count == 0) return new Transform[0];
            //Èº¹¥/µ¥¹¥
            Transform[] result = targets.ToArray();
            if(skillData.attackType == SkillAttackType.Group)
                return result;
            Transform min = result.Min(t => Vector3.Distance(t.position,skillTF.position));
            return new Transform[] { min };
        }
    }
}