using ns;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ARPGDemo.Skill
{
    ///<summary>
    ///
    ///</summary>
    public class DeployConfigFactory
    {
        private static Dictionary<string, object> cache;

        static DeployConfigFactory()
        {
            cache = new Dictionary<string, object>();
        }
        public static IAttackSelector CreateAttackSelector(SkillData skillData)
        {
            string className = string.Format("ARPGDemo.Skill.{0}AttackSelector", skillData.selectorType);
            return CreateObject<IAttackSelector>(className);
        }
        public static IImpactEffect[] CreateImpactEffect(SkillData skillData)
        {
            IImpactEffect[] impacts = new IImpactEffect[skillData.impacts.Length]; // skillData.ImpactEffect.Length
            for (int i = 0; i < impacts.Length; i++)
            {
                string className = string.Format("ARPGDemo.Skill.{0}ImpactEffect", skillData.impacts[i]);
                impacts[i] = CreateObject<IImpactEffect>(className);
            }
            return impacts;
        }

        private static T CreateObject<T>(string className) where T : class 
        {
            if (!cache.ContainsKey(className))
            {
                Debug.Log("fanshe");
                Type type = Type.GetType(className);
                object instance = Activator.CreateInstance(type) as T;
                cache.Add(className, instance);
            }
            return cache[className] as T;
        }
    }
}