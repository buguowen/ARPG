using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace AI.FSM
{
    public class TargetOutAttackTrigger : FSMTrigger
    {
        public override bool HandleTriggle(FSMBase fsm)
        {
            if (fsm.targetTF == null) return false;
            float distance = Vector3.Distance(fsm.targetTF.position, fsm.transform.position);
            return Mathf.Abs(distance - fsm.enemyStatus.attackDistance) > 0.1f;
        }

        public override void Init()
        {
            TriggerID = FSMTriggerID.TargetOutAttack;
        }
    }
}
