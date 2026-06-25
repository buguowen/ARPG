using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public class RectangleSelector : ISkillSelector
    {
        public GameObject[] SelectTarget(SkillData data, Transform skillTF)
        {
            float distance = data.config.impactDistance;
            Vector3 forward = skillTF.forward;

            RaycastHit[] targets = Physics.RaycastAll(skillTF.position, forward, distance);
            List<GameObject> result = new List<GameObject>();
            foreach (RaycastHit temp in targets)
            {
                foreach (string tag in data.config.impactTargetTags)
                {
                    if (temp.collider.CompareTag(tag))
                    {
                        result.Add(temp.collider.gameObject);
                        break;
                    }
                }
            }
            return result.ToArray();
        }
    }
}