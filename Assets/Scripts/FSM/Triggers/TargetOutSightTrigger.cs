using AI.FSM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    public class TargetOutSightTrigger : FSMTrigger
    {
        public override bool HandleTriggle(FSMBase fsm)
        {
            return fsm.targetTF == null;
        }

        public override void Init()
        {
            TriggerID = FSMTriggerID.TargetOutSight;
        }
    }
}
