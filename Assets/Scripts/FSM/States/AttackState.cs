using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace AI.FSM
{
    public class AttackState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.Attack;
        }

        private float atkTime;  //计时
        public override void ActionState(FSMBase fsm)
        {
            base.ActionState(fsm);
            if (atkTime <= Time.time)
            {
                //Debug.Log(atkTime);
                fsm.skillSystem.UseRandomSkill();
                atkTime = Time.time + fsm.enemyStatus.attackInterval;
            }
        }
    }
}
