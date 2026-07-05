using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    /// <summary>
    /// 条件类
    /// </summary>
    public abstract class FSMTrigger
    {
        //条件编号
        public FSMTriggerID TriggerID {  get; set; }
        //Init 初始化条件编号
        public FSMTrigger() { Init(); }
        public abstract void Init();
        //Handle 逻辑处理 是否满足条件 
        public abstract bool HandleTriggle(FSMBase fsm);
    }
}
