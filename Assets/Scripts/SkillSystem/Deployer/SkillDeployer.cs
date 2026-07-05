using ns;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using System;


namespace ARPGDemo.Skill
{
    ///<summary>
    ///
    ///</summary>
    public abstract class SkillDeployer : MonoBehaviour
    {
        private SkillData skillData;
        public SkillData SkillData
        {
            get { return skillData; }
            set
            {
                skillData = value;
                InitDeployer();
            }
        }

        private IAttackSelector selector;
        private IImpactEffect[] impactEffects;

        // 根据 skillData 创建算法对象
        private void InitDeployer()
        {
            //创建 算法对象

            //选区
            selector = DeployConfigFactory.CreateAttackSelector(skillData);
            //影响
            impactEffects = DeployConfigFactory.CreateImpactEffect(skillData);

        }


        //获取 选区敌人
        public void CalculateTargets()
        {
            Transform[] result =  selector.SelectTarget(skillData, transform);
            List<GameObject> targets = new List<GameObject>();
            targets.AddRange(result.Select(t => t.gameObject));
            skillData.attackTargets = targets.ToArray();

            foreach (GameObject t in skillData.attackTargets)
            {
                print(t);
            }
        }
        //影响 目标
        public void ImpactTargets()
        {
            for(int i = 0; i < impactEffects.Length; i++)
            {
                impactEffects[i].Excute(this);
            }
        }
        public abstract void DeploySkill();
    }
}