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
        public Transform[] SelectTarget(SkillData data, Transform skillTF)
        {
            Collider[] targetsColliders = Physics.OverlapSphere(skillTF.position, data.distance);
            List<Transform> target = new List<Transform>();
            foreach(Collider temp in targetsColliders)
            {
                foreach(string tag in data.targetTags)
                {
                    if(temp.CompareTag(tag))
                    {
                        Vector3 dirToTarget = temp.transform.position - skillTF.position;
                        float angle = Vector3.Angle(skillTF.forward, dirToTarget);
                        if(angle + angle <= data.angle)
                        {
                            target.Add(temp.transform);
                        }
                    }
                    break;
                }
            }
            return target.ToArray();
        }
    }
}