using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InputController
{
    ///<summary>
    /// 数据结构: 输入快照
    ///     - 存储当前帧, 标准化的纯净输入状态
    ///     - 解耦输入采用和业务响应
    ///</summary>
    public struct FrameInputSnapshot
    {
        public Vector2 moveDir;     // 移动输入方向
        public Vector2 lookDelta;   // 视角偏移增量
        public bool jumpTriggered;  // 跳跃触发
        public bool rollTriggered;  // 翻滚触发

        public bool drinkHpTriggered; //喝药触发: 增加HP

        public bool simpleAttackTriggered;  // 普攻触发
        public bool defenceTriggered;   // 防御触发

        public bool skillOneTriggered;  //第一个技能框的技能触发
        public bool skillTwoTriggered;  //第二个技能框的技能触发
        public bool skillThreeTriggered;    //第三个技能框的技能触发
    }
}