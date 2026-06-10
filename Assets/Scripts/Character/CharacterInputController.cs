using Skill;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    ///<summary>
    /// 角色输入控制
    ///     1. 检测用户输入
    ///</summary>
    
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterInputController : MonoBehaviour
    {
        private CharacterMotor chMotor;
        private CharacterSkillSystem chSkill;

        private float inputX;
        private float inputZ;

        private void Awake()
        {
            chMotor = GetComponent<CharacterMotor>();
            chSkill = GetComponent<CharacterSkillSystem>();
        }
        private void Update()
        {
            inputX = Input.GetAxis("Horizontal");
            inputZ = Input.GetAxis("Vertical");

            chMotor.Move(inputZ, inputX);

            if(Input.GetKeyDown(KeyCode.Alpha1))
            {
                chSkill.UseSkill(0);
            }
        }
    }
}