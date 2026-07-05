using ARPGDemo.Character;
using ARPGDemo.Skill;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ARPGDemo.Skill
{
    ///<summary>
    ///
    ///</summary>
    public class DamageImpactEffect : IImpactEffect
    {
        //SkillData skillData;    
        public void Excute(SkillDeployer deployer)
        {
            //传数据
            //skillData = deployer.SkillData;
            //传脚本，开启协程
            deployer.StartCoroutine(RepeatDamage(deployer));
        }

        private IEnumerator RepeatDamage(SkillDeployer deployer)
        {
            /*重复攻击
             * 攻击一次 间隔一段时间{协程} 再次攻击 直至持续时间结束
             * 1. 记录时间 增加攻击间隔 大于持续时间结束
             * 2. 一次攻击 重新计算受击物体
             */

            // 0 1 1   1  2  2   2 3 3    
            float atkTime = 0;
            do
            {
                 OnceDamage(deployer.SkillData);
                yield return new WaitForSeconds(deployer.SkillData.damageInterval);
                atkTime += deployer.SkillData.damageInterval;
                deployer.CalculateTargets();

            }while(atkTime < deployer.SkillData.durationTime);      //<?   <=?

        }
        private void OnceDamage(SkillData skillData)
        {
            //获取 状态类对象
            float atk = skillData.damage * skillData.Owner.GetComponent<CharacterStatus>().baseATK;
            //对每个目标 执行伤害方法
            for (int i = 0; i < skillData.attackTargets.Length; i++)
            {
                var status = skillData.attackTargets[i].GetComponent<CharacterStatus>();
                status.Damage(atk);
            }

        }
    }
}