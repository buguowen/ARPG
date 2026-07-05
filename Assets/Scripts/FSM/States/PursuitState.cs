using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    public class PursuitState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.Pursuit;
        }
        public override void EnterState(FSMBase fsm)
        {
            base.EnterState(fsm);
            // attack03 充当 walk
            fsm.anim.SetBool(fsm.enemyStatus.animParams.attack03, true);
        }
        public override void ActionState(FSMBase fsm)
        {
            base.ActionState(fsm);
            fsm.MoveToTarget(fsm.targetTF.position,fsm.enemyStatus.attackDistance,fsm.walkSpeed);
        }
        public override void ExitState(FSMBase fsm)
        {
            base.ExitState(fsm);
            fsm.StopMove();
            fsm.anim.SetBool(fsm.enemyStatus.animParams.attack03, false);
        }
    }
}
