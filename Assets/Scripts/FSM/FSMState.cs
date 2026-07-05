using AI.FSM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;

namespace AI.FSM
{
    /// <summary>
    /// 状态类
    /// </summary>
    public abstract class FSMState
    {
        //ID 状态编号
        public FSMStateID StateID {  get; set; }

        //Dictionary 映射表 条件列表
        public Dictionary<FSMTriggerID, FSMStateID> map; 
        public List<FSMTrigger> Triggers;

        //初始化 状态编号 映射表 条件列表
        public FSMState()
        { 
            map = new Dictionary<FSMTriggerID, FSMStateID> ();
            Triggers = new List<FSMTrigger> ();

            Init(); 
        }
        public abstract void Init();

        //添加映射表 创建条件对象、存入条件列表
        public void AddMap(FSMTriggerID triggerID,FSMStateID stateID)
        {
            map.Add(triggerID, stateID);
            CreateTrigger(triggerID);
        }
        private void CreateTrigger(FSMTriggerID triggerID)
        {
            Type type = Type.GetType("AI.FSM." + triggerID + "Trigger");
            FSMTrigger trigger = Activator.CreateInstance(type) as FSMTrigger;
            Triggers.Add(trigger);
        }
        //判断条件
        public void Reason(FSMBase fsm)
        {
            for (int i = 0; i < Triggers.Count; i++)
            {
                //判断条件
                if (Triggers[i].HandleTriggle(fsm))
                {//满足条件：1. 从映射表中获取状态ID  2. 改变状态
                    FSMStateID stateID = map[Triggers[i].TriggerID];
                    fsm.ChangeActiveState(stateID);
                    return;
                }
            }
        }

        //
        public virtual void EnterState(FSMBase fsm) { }
        public virtual void ActionState(FSMBase fsm) { }
        public virtual void ExitState(FSMBase fsm) { }
    }
}
