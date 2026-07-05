using System.Collections;
using System.Collections.Generic;
using UnityEngine;

///<summary>
///
///</summary>
namespace ARPGDemo.Character
{
    [System.Serializable]  //可以序列化  将当前对象 “嵌入” 脚本后，可以在编辑器里看到
    public class CharacterAnimationParameter
    {
        public string run = "run";
        public string dead = "dead";
        public string idle = "idle";
        public string attack01 = "attack1";
        public string attack02 = "attack2";
        public string attack03 = "attack3";
        public string walk = "walk";
    }
}