using ARPGDemo.Skill;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

///<summary>
///角色输入控制器
///</summary>

namespace ARPGDemo.Character
{
    [RequireComponent(typeof(CharacterMotor),typeof(PlayerStatus))]
    public class CharacterInputController : MonoBehaviour
    {
        private FixedJoystick joystick;
        private Button[] buttons;
        private CharacterMotor motor;
        private Animator animator;
        private PlayerStatus status;
        private CharacterSkillSystem skillSystem;
        private void Awake()
        {
            //查找组件
            joystick = FindObjectOfType<FixedJoystick>();
            buttons = FindObjectsOfType<Button>();
            motor = GetComponent<CharacterMotor>();
            status = GetComponent<PlayerStatus>();
            animator = GetComponentInChildren<Animator>();
            skillSystem = GetComponent<CharacterSkillSystem>();
        }
        private void Update()
        {
            OnjoystickMove();
        }
        //注册事件
        private void OnEnable()
        {
            //OnjoystickMove();
            //OnjoystickMoveStart();

            foreach (var button in buttons)
            {
                button.onClick.AddListener(delegate ()
                {
                    this.OnSkillButtonDown(button);
                });
            }

        }


        //注销事件
        private void OnDisable()
        {
            foreach (var button in buttons)
            {
                button.onClick.RemoveListener(delegate ()
                {
                    this.OnSkillButtonDown(button);
                });
            }
        }

        private void OnjoystickMove()
        {
            //调用马达移动 
            //x , y 对应什么
            Vector3 dir = new Vector3(joystick.Direction.x, 0, joystick.Direction.y);
            motor.Movement(dir);

        }
        private void OnSkillButtonDown(Button button)
        {
            print("kill you");
            int id = 0;
            switch(button.name)
            {
                case "Button":
                    id = 1;
                    break;
                case "Button01":
                    id = 2;
                    break;
                case "Button02":
                    id = 3;
                    break;
            }
            //准备技能
            //生成技能
            //CharacterSkillManager skillManager = GetComponent<CharacterSkillManager>();
            //SkillData data = skillManager.PrepareSkill(id);
            //if (data != null) skillManager.GenerateSkill(data); //技能准备好 生成
            skillSystem.AttackUseSkill(id);
            //animator.SetBool(status.animParams.attack01, true);
        }
    }
}