using Common;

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


        private CharacterAnimation characterAnim;
        private CharacterController characterCtrl;


        private void Awake()
        {
            characterAnim = GetComponentInChildren<CharacterAnimation>();
            characterCtrl = GetComponent<CharacterController>();
        }

        public void Move(float forward, float right)
        {
            // 重力
            characterCtrl.Move(Vector3.up * -GRAVITY * Time.deltaTime);

            if(forward == 0 && right == 0)
            {
                characterAnim.PlayAnimation("Idle");
                return;
            }

            transform.LookAtTarget(new Vector3(right, 0, forward), rotateSpeed);
            characterCtrl.Move(transform.forward * moveSpeed * Time.deltaTime);
            characterAnim.PlayAnimation("Move");
        }
    }
}