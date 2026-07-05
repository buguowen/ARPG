using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    /// <summary>
    /// 巡逻模式
    /// </summary>
    public enum PatrolMode
    {
        /// <summary>
        /// 单次
        /// </summary>
        Once,
        /// <summary>
        /// 循环
        /// </summary>
        Loop,
        /// <summary>
        /// 枚举
        /// </summary>
        PingPong,
    }
}
