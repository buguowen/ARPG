using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.FSM
{
    public class AIConfigurationReader
    {
        //存储的数据结构
        //大字典 key-状态 value映射
        //小字典 key-条件 value状态
        // <状态, 条件-状态>
        //公开读 私有写
        public Dictionary<string,Dictionary<string,string>> Map {  get; private set; }

        public AIConfigurationReader(string fileName)
        {
            Map = new Dictionary<string, Dictionary<string, string>>();

            //读取配置文件
            string configFile =  ConfigurationReader.GetConfigFile(fileName);
            //解析配置文件
            ConfigurationReader.Reader(configFile, BuildMap);
        }

        // - BuildMap循环被调用
        // - 设置成员变量mainKey 存储状态[XXX] 使用上一次调用的东西
        private string mainKey;
        private void BuildMap(string line)
        {
            //1. 空白
            // - 去除空白 \r\n{?} 
            // - 空行为""
            line = line.Trim();
            if(string.IsNullOrEmpty(line)) return;

            //2. MainKey
            if(line.StartsWith("["))
            {
                //状态
                // - 减2
                // - [Idle] -> Idle
                // - 去掉两个不要的 减2
                mainKey = line.Substring(1,line.Length - 2);
                Map.Add(mainKey, new Dictionary<string, string>());
            }
            //3. MainValue
            else
            {
                //映射 
                string[] keyValue = line.Split('>');
                Map[mainKey].Add(keyValue[0], keyValue[1]);
            }
        }
    }
}
