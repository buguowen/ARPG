using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    /// <summary>
    /// 生命值为0条件
    /// </summary>
    public class NoHealthTrigger : FSMTrigger
    {
        public override void Init()
        {
            TriggerID = FSMTriggerID.NoHealth;
        }
        public override bool HandleTriggle(FSMBase fsm)
        {
            return fsm.enemyStatus.Hp <= 0;
        }

    }
}
