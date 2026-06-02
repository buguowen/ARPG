using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    ///<summary>
    /// [Transform工具类]
    ///     > 为Transform提供方便的扩展方法/工具函数
    ///</summary>
    public static class TransformHelper
    {
        public static Transform GetChildByName(this Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null) return child;

            int count = parent.childCount;
            for(int i=0; i< count; ++i)
            {
                child = parent.GetChild(i);
                Transform result = child.GetChildByName(name);
                if (result != null) return result;
            }

            return null;
        }
        public static void LookAtTarget(this Transform tf, Vector3 targetDir, float rotateSpeed)
        {
            if (targetDir == Vector3.zero) return;

            Quaternion dir = Quaternion.LookRotation(targetDir);
            tf.rotation = Quaternion.Lerp(tf.rotation, dir, rotateSpeed);
        }
    }
}