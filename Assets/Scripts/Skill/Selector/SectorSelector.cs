using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// [Ñ¡ÔñÆ÷] ÉÈÐÎ
    ///</summary>
    public class SectorSelector : ISkillSelector
    {
        public GameObject[] SelectTarget(SkillData data, Transform skillTF)
        {
            Collider[] targetsColliders = Physics.OverlapSphere(skillTF.position, data.attackDistance);
            List<GameObject> target = new List<GameObject>();
            foreach (Collider temp in targetsColliders)
            {
                foreach (string tag in data.attackTargetTags)
                {
                    if (temp.CompareTag(tag))
                    {
                        Vector3 dirToTarget = temp.transform.position - skillTF.position;
                        float angle = Vector3.Angle(skillTF.forward, dirToTarget);
                        if (angle <= data.attackAngle * 0.5f)
                        {
                            target.Add(temp.gameObject);
                        }
                        break;
                    }
                }
            }
            return target.ToArray();
        }
    }
}