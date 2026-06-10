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
    public class SkillData
    {
        public int id;
        public string name;
        public string description;

        // 决定能否释放技能
        public float coolTime;
        public int costSp;

        // 决定技能有效范围
        public float distance;
        public float angle;
        public string[] targetTags;

        // 决定技能表现
        public string animName;
        public GameObject hitFxPrefab;  //命中特效预制体

        // 技能释放器
        public string selectorName;
        public string[] impactNames;

        // 技能伤害比率
        public float attackRatio;
    }
}