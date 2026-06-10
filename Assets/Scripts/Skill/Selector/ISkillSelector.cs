using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 技能选择接口
    ///     1. 返回技能命中范围的目标
    ///</summary>
    public interface ISkillSelector
    {
        GameObject[] SelectTarget(SkillData data, Transform skillTF);
    }
}