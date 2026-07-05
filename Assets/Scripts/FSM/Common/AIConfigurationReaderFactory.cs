using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.FSM
{
    ///<summary>
    ///工厂类 缓存 
    ///</summary>
    public class AIConfigurationReaderFactory
    {

        private static Dictionary<string, AIConfigurationReader> cache;
        
        //静态构造函数前面 不需要 访问修饰符
        static AIConfigurationReaderFactory()
        {
            cache = new Dictionary<string, AIConfigurationReader>();
        }
        public static Dictionary<string,Dictionary<string,string>> GetMap(string fileName)
        {
            if(!cache.ContainsKey(fileName))
            {
                cache.Add(fileName,new AIConfigurationReader(fileName));
            }
            return cache[fileName].Map;
        }
    }
}