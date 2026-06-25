using Skill;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Config
{
    ///<summary>
    /// 技能数据配置
    ///</summary>
    [CreateAssetMenu(fileName = "newSkillData", menuName = "GameConfig/Skill")]
    public class SkillDataConfig : ScriptableObject
    {
        public int id;  //技能id, 用于释放技能
        
        public float coolTime;    //使用技能后的冷却时间
        //public float costSp;    //技能消耗的SP

        public float impactDistance; //技能影响范围
        public float impactAngle; //技能影响角度
        public string[] impactTargetTags;   //技能影响标签

        public float durationTime; //技能持续时间
        public float interval;  //技能释放间隔, 一次释放作用多次

        public int damage;    //技能基础伤害
        //public float ratio;     //伤害倍率: 角色BaseAttack × attackRatio

        public SkillAttackType skillAttackType;
        public SkillSelectorType skillSelectorType;

        public GameObject skillPrefab;
        public string animName;
        public GameObject hitFxPrefab;  //受击预制体

        //public int nextBatterId;    //连击下一个
    }
}