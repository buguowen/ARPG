using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    ///<summary>
    ///变换组件助手类
    ///</summary>
    public static class TransformHelper
    {
        /// <summary>
        /// 未知路径，查找子物体
        /// </summary>
        /// <param name="transform">父物体</param>
        /// <param name="childName">子物体名称</param>
        /// <returns></returns>
        public static Transform FindChildByName(this Transform transform, string childName)
        {
            Transform resultTF = transform.Find(childName);
            if (resultTF != null) return resultTF;

            for (int i = 0; i < transform.childCount; i++)
            {
                resultTF = FindChildByName(transform.GetChild(i), childName);
                if (resultTF != null) return resultTF;
            }

            return null;
        }
    }
}