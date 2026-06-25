using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ARPGDemo.Common;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public class CircleSelector : ISkillSelector
    {
        public GameObject[] SelectTarget(SkillData data, Transform skillTF)
        {
            float r = data.config.impactDistance;
            Collider[] targets = Physics.OverlapSphere(skillTF.position, r);
            List<GameObject> result = new List<GameObject>();
            foreach (Collider temp in targets)
            {
                foreach (string tag in data.config.impactTargetTags)
                {
                    if (temp.CompareTag(tag))
                    {
                        result.Add(temp.gameObject);
                        break;
                    }
                }
            }
            return result.ToArray();
        }
    }
}