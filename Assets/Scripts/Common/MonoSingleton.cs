using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    ///<summary>
    /// [单例类]
    ///     1. 脚本
    ///     2. 场景中只有一个实例
    ///     3. 切换场景不销毁
    ///</summary>
    public class MonoSingleton<T> : MonoBehaviour 
        where T:MonoBehaviour
    {
        private static T m_instance;
        public static T Instance
        {
            get
            {
                if(m_instance == null)
                {
                    // 如果有手动拖拽的组件
                    m_instance = FindObjectOfType<T>();

                    if(m_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).Name);
                        m_instance = go.AddComponent<T>();
                        DontDestroyOnLoad(go);
                    }
                }
                return m_instance;
            }
        }
    }
}