using Config;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    [Serializable]
    public class SkillData
    {
        public SkillDataConfig config;

        public GameObject owner;
    }
}