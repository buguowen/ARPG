using Common;
using InputController;
using Skill;

using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// 输入管理器
    ///     1. 采样输入
    ///     2. 存储输入快照
    ///</summary>

    public class InputBroker : MonoSingleton<InputBroker>
    {
        private FrameInputSnapshot snapshot;
        public FrameInputSnapshot Snapshot => snapshot;

        private void Update()
        {
            PollHardware();
        }

        private void PollHardware()
        {
            float rawX = Input.GetAxisRaw("Horizontal");
            float rawY = Input.GetAxisRaw("Vertical");
            Vector2 rawMove = new Vector2(rawX, rawY);
            snapshot.moveDir = rawMove.normalized;

            float lookX = Input.GetAxis("Mouse X");
            float lookY = Input.GetAxis("Mouse Y");
            snapshot.lookDelta = new Vector2(lookX, lookY);

            bool isJumpPressd = Input.GetKeyDown(KeyCode.Space);
            bool isRoll = Input.GetKeyDown(KeyCode.LeftShift);

            bool isDrinkHp = Input.GetKeyDown(KeyCode.F);

            bool isSimpleAttackPressd = Input.GetKeyDown(KeyCode.Mouse0);
            bool isDefencePressed = Input.GetKeyDown(KeyCode.Mouse2);

            bool isSkillOne = Input.GetKeyDown(KeyCode.Q);
            bool isSkillTwo = Input.GetKeyDown(KeyCode.E);
            bool isSkillThree = Input.GetKeyDown(KeyCode.R);

            snapshot.jumpTriggered = isJumpPressd;
            snapshot.rollTriggered = isRoll;

            snapshot.drinkHpTriggered = isDrinkHp;

            snapshot.simpleAttackTriggered = isSimpleAttackPressd;
            snapshot.defenceTriggered = isDefencePressed;

            snapshot.skillOneTriggered = isSkillOne;
            snapshot.skillTwoTriggered = isSkillTwo;
            snapshot.skillThreeTriggered = isSkillThree;
        }
    }
}