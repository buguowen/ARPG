using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Config
{
    public abstract class CharacterConfig : ScriptableObject
    {
        [Header("基础属性")]
        public float maxHp;
        public float maxSp;

        [Header("战斗属性")]
        public float baseAttack;    
        public float baseDefence;
        public float attackDistance;    // 普通攻击距离
        public float attackSpeed;   // 普通攻击速度
        public Transform hitFxTF;   // 受击挂载点
    }
}