using System;
using System.Collections.Generic;
using UnityEngine;

namespace ARPGDemo.Config
{
    // 配置数据接口: 保证数据有id字段
    public interface IConfigData
    {
        int Id { get; }
    }

    ///<summary>
    /// [配置基类]
    ///     1. ConfigManager存储该类对象
    ///     2. 存储某个配置的映射字典, 提供获取该配置, 加载该配置的接口
    ///</summary>
    public abstract class BaseConfig<T> where T: IConfigData
    {
        private const string CONFIG_PATH = "Config/";
        
        private bool isLoaded = false;

        protected abstract string FileName{ get; }
        protected Dictionary<int, T> dataDic = new Dictionary<int, T>();

        // 1. 获取单个配置
        public T Get(int id)
        {
            if(!isLoaded)
            {
                Load();
            }
            dataDic.TryGetValue(id, out T result);  //?

            return result;
        }

        // 2. 获取全部配置(IEnumerable //?
        public IEnumerable<T> GetdAll()
        {
            if (!isLoaded)
            {
                Load();
            }
            return dataDic.Values;
        }

        // 3. 加载配置
        private void Load()
        {
            // 1.json
            TextAsset asset = Resources.Load<TextAsset>(CONFIG_PATH + FileName);
            if(asset == null)
            {
                Debug.Log($"[Config] 找不到配置文件 Path:{CONFIG_PATH + FileName}");
                return;
            }
            string json = asset.text;

            // 2.json->object
            JsonWrapper<T> wrapper = JsonUtility.FromJson<JsonWrapper<T>>(json);
            if(wrapper?.items != null)
            {
                foreach(T item in wrapper.items)    //?
                {
                    dataDic[item.Id] = item;

                    // 约束了T一定实现了接口, 所以不需要再判断
                    //// 需要获取 T 的字段: 接口/反射    //?
                    //if(item is IConfigData configData)
                    //{
                    //    dataDic[configData.Id] = item;
                    //}
                }
            }

            // 3.更新状态
            isLoaded = true;
        }

        // Json数组包装类
        //  JsonUtility不支持顶层数组, 需要包装成对象{}
        [Serializable]
        class JsonWrapper<T>    
        {
            public T[] items;
        }
    }
}