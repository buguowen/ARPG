using System.Collections;
using System.Collections.Generic;
using UnityEngine;

///<summary>
///角色马达：控制角色运动
///</summary>

namespace ARPGDemo.Character
{
    public class CharacterMotor : MonoBehaviour
    {
        public float moveSpeed;
        public float rotateSpeed;
        private CharacterController controller;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
        }
        //注视目标方向 并 旋转
        public void LookAtTarget(Vector3 direction)
        {
            if(direction == Vector3.zero) return;
            Quaternion dirQuater = Quaternion.LookRotation(direction);
            transform.rotation =  Quaternion.Lerp(transform.rotation, dirQuater, rotateSpeed * Time.deltaTime);
        }

        //移动
        public void Movement(Vector3 direction)
        {
            LookAtTarget(direction);
            if (direction == Vector3.zero) return;
            Vector3 forward = transform.forward;
            forward.y = -1;
            controller.Move(forward * moveSpeed *Time.deltaTime);
        }
    }
}