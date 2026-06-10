using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    ///<summary>
    /// [资源管理器]
    ///     > 处理加载资源逻辑
    ///     > 脚本: 异步加载
    ///</summary>
    public class ResourceManager : MonoSingleton<ResourceManager>
    {
        public T Load<T>(string path) where T:Object
        {
            return Resources.Load<T>(path);
        }
    }
}