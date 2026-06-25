using ARPGDemo.Character;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        public Transform Target { get => target; set => target = value; }
        [SerializeField] private Vector2 targetDistance;
        [SerializeField] private Vector2 pitchMinMax;
        [SerializeField] private Vector2 rotateSensitivity;
        
        private float _yaw; //水平旋转角度（绕世界 Y 轴）
        private float _pitch;   //俯仰角度（绕相机局部 X 轴）

        private void Start()
        {
            _yaw = transform.eulerAngles.y;
            _pitch = transform.eulerAngles.x;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            Vector2 lookInput = InputBroker.Instance.Snapshot.lookDelta;
            _yaw += lookInput.x * rotateSensitivity.x;
            _pitch += lookInput.y * rotateSensitivity.y;
            _pitch = Mathf.Clamp(_pitch, pitchMinMax.x, pitchMinMax.y);

            Quaternion rotation = Quaternion.Euler(-_pitch, _yaw, 0);
            Vector3 position = target.position - (rotation * Vector3.forward * targetDistance.x) + (rotation * Vector3.up * targetDistance.y); ;

            transform.rotation = rotation;
            transform.position = position;
        }

        public Vector3 GetHorizontalForward()
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            return forward.normalized;
        }

        public Vector3 GetHorizontalRight()
        {
            Vector3 right = transform.right;
            right.y = 0f;
            return right.normalized;
        }
    }
}