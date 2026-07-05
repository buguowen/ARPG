using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    /// <summary>
    /// 死亡状态
    /// </summary>
    public class DeadState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.Dead;
        }
        //死亡动画已经在*角色状态类*里播放，不需要在状态机里播放
        public override void EnterState(FSMBase fsm)
        {
            base.EnterState(fsm);
            //禁用状态机
            fsm.enabled = false;
        }
       
    }
}
