using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Config
{
    [CreateAssetMenu(fileName = "newPlayerConfig", menuName = "GameConfig/Character/Player")]
    public class PlayerConfig : CharacterConfig
    {
        public float maxExp;
    }
}