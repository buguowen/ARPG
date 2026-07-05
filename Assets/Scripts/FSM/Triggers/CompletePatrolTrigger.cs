using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    public class CompletePatrolTrigger : FSMTrigger
    {
        public override bool HandleTriggle(FSMBase fsm)
        {
            return fsm.isPartrolComplete;
        }

        public override void Init()
        {
            TriggerID = FSMTriggerID.CompletePatrol;
        }
    }
}
