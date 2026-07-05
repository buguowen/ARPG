using ARPGDemo.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    public class TargetHPZeroTrigger : FSMTrigger
    {
        public override bool HandleTriggle(FSMBase fsm)
        {
            return fsm.targetStatus.Hp <= 0;
        }

        public override void Init()
        {
            TriggerID = FSMTriggerID.TargetHPZero;
        }
    }
}
