using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;

namespace AI.FSM
{
    /// <summary>
    /// 发现目标条件
    /// </summary>
    public class SawTargetTrigger : FSMTrigger
    {
        public override bool HandleTriggle(FSMBase fsm)
        {
            return fsm.targetTF!=null;
        }

        public override void Init()
        {
            TriggerID = FSMTriggerID.SawTarget;
        }
    }
}
