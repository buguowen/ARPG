using Character;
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
        protected SkillData skillData;
        protected CharacterStatus caster;

        public CharacterStatus Caster => caster;

        public void InitData(CharacterStatus caster, SkillData data)
        {
            this.skillData = data;
            this.caster = caster;
        }

        public abstract void DeploySkill();
    }
}