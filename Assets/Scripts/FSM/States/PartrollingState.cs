using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    ///<summary>
    ///巡逻模式
    ///</summary>
    public class PartrollingState : FSMState
    {
        public override void Init()
        {
            StateID = FSMStateID.Partrolling;
        }
        public override void EnterState(FSMBase fsm)
        {
            base.EnterState(fsm);
            fsm.isPartrolComplete = false;
        }
        public override void ActionState(FSMBase fsm)
        {
            base.ActionState(fsm);

            switch (fsm.patrolMode)
            {
                case PatrolMode.Once:
                    OncePatrolling(fsm);
                    break;
                case PatrolMode.Loop:
                    LoopPatrolling(fsm);
                    break;
                case PatrolMode.PingPong:
                    PingPongPatrolling(fsm);
                    break;
            }
        }

        //单次巡逻
        //- A->B->C;
        private int index;
        private void OncePatrolling(FSMBase fsm)
        {
            //2. 到达目标点？ 前往下一个目标点？ 是否是最后一个目标点
            //   distance     index++           length-1
            if(Vector3.Distance(fsm.transform.position, fsm.wayPoints[index].position) <= 1f)
            {
                //到达目标点后
                //- 是最后一个目标 巡逻完成 返回
                //- 否则 去下一个目标点 
                if (index == fsm.wayPoints.Length - 1)
                {
                    fsm.isPartrolComplete = true;
                    return;
                }
                index++;
            }
            //1. 前往目标点
            fsm.MoveToTarget(fsm.wayPoints[index].position,0,fsm.walkSpeed);
            
        }
        //循环巡逻
        //- A->B->C->A->B->C...
        private void LoopPatrolling(FSMBase fsm)
        {
            if (Vector3.Distance(fsm.transform.position, fsm.wayPoints[index].position) <= 1f)
            {
                index = (index+1)%fsm.wayPoints.Length;
            }
            fsm.MoveToTarget(fsm.wayPoints[index].position, 0, fsm.walkSpeed);
        }

        private void PingPongPatrolling(FSMBase fsm)
        {
            if (Vector3.Distance(fsm.transform.position, fsm.wayPoints[index].position) <= 1f)
            {
                if(index == fsm.wayPoints.Length - 1)
                {
                    Array.Reverse(fsm.wayPoints);
                    //index++;
                    // - 不加index++ 实际上是 A-B-C-C-B-A
                    // - 因为会判断距离，所以加不加无所谓，一帧区别人类也看不出来
                }
                index = (index + 1) % fsm.wayPoints.Length;
            }
            fsm.MoveToTarget(fsm.wayPoints[index].position, 0, fsm.walkSpeed);
        }


    }
}