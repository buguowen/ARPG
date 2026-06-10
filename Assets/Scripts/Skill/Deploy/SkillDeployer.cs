using ARPGDemo.Character;
using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 技能释放基类[抽象类]
    ///     1. 挂载在技能预制体上
    ///     2. 存储技能SKillData
    ///     3. 提供接口:
    ///         - 初始化技能
    ///         - 释放技能
    ///</summary>
    public abstract class SkillDeployer : MonoBehaviour
    {
        // 策略对象 //?策略模式是什么,怎么理解
        protected ISkillSelector selector;
        protected ISelfImpact[] selfImpacts;
        protected ITargetImpact[] targetImpacts;

        protected SkillData _skillData;
        public SkillData SkillData
        {
            get{ return _skillData; }
            set
            {
                if(value == null)
                {
                    Debug.Log($"[SkillDeployer] SkillData属性Set传入Value==null");
                    return;
                }
                _skillData = value;

                //工厂创建策略
                selector = DeployerConfigFactory.CreateSelector(_skillData);
                selfImpacts = DeployerConfigFactory.CreateSelfImpact(_skillData).ToArray();
                targetImpacts = DeployerConfigFactory.CreateTargetImpact(_skillData).ToArray();
            }
        }

        // 释放技能
        public abstract void DeploySkill();


        /* 选取目标
         * 1. 让子类（MeleeSkillDeployer）可以调用，不需要直接访问 selector 字段
         * 2. 可以在这里统一处理"找不到目标"的日志或回退逻辑
         */
        public GameObject[] SelectTarget()
        {
            GameObject[] targets = selector.SelectTarget(_skillData, this.transform);
            if (targets == null || targets.Length == 0) return null;
            return targets;
        }
        // 回收技能
        public void CollectSkill()
        {
            if (_skillData.durationTime > 0)
                GameObjectPool.Instance.CollectGameObject(this.gameObject, _skillData.durationTime);
            else
                GameObjectPool.Instance.CollectGameObject(this.gameObject);
        }
    }
}