using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    ///<summary>
    ///Ìõ¼þ±àºÅ
    ///</summary>
    public enum FSMTriggerID
    {
        NoHealth,
        SawTarget,
        TargetIntoAttack,
        TargetOutAttack,
        TargetOutSight,
        TargetHPZero,
        CompletePatrol,
    }
}