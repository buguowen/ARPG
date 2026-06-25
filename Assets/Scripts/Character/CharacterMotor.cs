using Character;
using Common;
using InputController;
using Skill;
using System;
using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// 角色马达类
    ///     1. 提供接口: 移动, 旋转...
    ///</summary>
    
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        [SerializeField] private float moveSpeed;
        [SerializeField] private float rotateSpeed;
        private const float GRAVITY = 9.8f;

        [SerializeField] private CameraController camController;
        public CameraController CamController { get => camController; set => camController = value; }
        private CharacterAnimation characterAnim;
        private CharacterController characterCtrl;
        private CharacterSkillSystem chSkillSystem;


        private void Awake()
        {
            characterAnim = GetComponentInChildren<CharacterAnimation>();
            characterCtrl = GetComponent<CharacterController>();
            chSkillSystem = GetComponent<CharacterSkillSystem>();
        }

        private void Update()
        {
            Move();

            Skill();
        }

        private void Skill()
        {
            FrameInputSnapshot input = InputBroker.Instance.Snapshot;
            if(input.drinkHpTriggered)
            {
                Debug.Log("drinkHpTriggered");
            }
            if(input.simpleAttackTriggered)
            {
                Debug.Log("simpleAttackTriggered");
            }
            if(input.defenceTriggered)
            {
                Debug.Log("defenceTriggered");
            }
            if(input.skillOneTriggered)
            {
                Debug.Log("skillOne");
                chSkillSystem.UseSkill(0);
            }
            if(input.skillTwoTriggered)
            {
                Debug.Log("skillTwo");
                chSkillSystem.UseSkill(1);
            }
            if (input.skillThreeTriggered)
            {
                Debug.Log("skillThree");
                chSkillSystem.UseSkill(2);
            }
        }

        public void Move()
        {
            FrameInputSnapshot input = InputBroker.Instance.Snapshot;

            Vector3 targetDirection = CalculateCameraRelativeDirection(input.moveDir);

            float inputMagnitude = input.moveDir.magnitude;
            Vector3 moveVelocity = targetDirection * (moveSpeed * inputMagnitude);

            moveVelocity.y = -GRAVITY;

            if (targetDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }

            characterCtrl.Move(moveVelocity * Time.deltaTime);
        }

        private Vector3 CalculateCameraRelativeDirection(Vector2 moveInput)
        {

            Vector3 camForward = camController.GetHorizontalForward();
            Vector3 camRight = camController.GetHorizontalRight();

            Vector3 targetDir = (camForward * moveInput.y) + (camRight * moveInput.x);
            return targetDir.normalized;
        }
    }
}