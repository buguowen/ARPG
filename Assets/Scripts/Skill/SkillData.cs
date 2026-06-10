using ARPGDemo.Config;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 技能数据类
    ///     > 序列化 | 持久化数据
    ///     > 存储一个技能的静态数据
    ///</summary>
    
    [Serializable]
    public class SkillData : IConfigData
    {
        public int id;
        public string name;
        public string description;
        public int level;
        public bool activated;  //?技能激活状态? 运行时的状态?

        // 决定能否释放技能
        public float coolTime;
        public int costSp;
        public float coolRamain;    //?运行时状态也放这里? 这里不是配置静态数据的地方吗? 业界标准也这样做吗?

        // 决定技能有效范围
        public float attackDistance;
        public float attackAngle;
        public string[] attackTargetTags;

        // 持续时间, 伤害间隔
        public float durationTime;
        public float damageInterval;        

        // 技能释放器
        public string selectorName;
        public string[] impactNames;

        // 技能伤害
        public int damage;
        public SkillAttackType skillAttackType;
        public SelectorType skillSelectorType;
        public float attackRatio;

        // 运行时
        [HideInInspector] public GameObject owner;
        [HideInInspector] public GameObject[] attackTargets;

        // 资源加载
        public string prefabName;
        public GameObject skillPrefab;
        public string animName;
        public string hitFxName;
        public GameObject hitFxPrefab;  //命中特效预制体

        // 连招
        public int nextBatterId;

        public int Id => id;
    }
}