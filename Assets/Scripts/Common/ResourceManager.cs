using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace Common
{
    ///<summary>
    ///资源管理器
    ///</summary>
    public class ResourceManager
    {
        //name path Dic
        private static Dictionary<string, string> configMap;
        //静态构造函数 初始化静态成员
        //初始化字典
        static ResourceManager() 
        {
            configMap = new Dictionary<string, string>();
            //加载
            string fileContent = ConfigurationReader.GetConfigFile("ConfigMap.txt");
            //解析
            ConfigurationReader.Reader(fileContent, BuildMap);
        }

        private static void BuildMap(string line)
        {
            string[] keyValue = line.Split('=');
            configMap.Add(keyValue[0].Replace(".prefab", string.Empty), 
                keyValue[1].Replace(".prefab", string.Empty));
        }

        //读取文件
        //        private static string GetConfigFile(string filename)
        //        {
        //            //1. 
        //            //string url = "file://" + Application.streamingAssetsPath + "/ConfigMap.txt";
        //            string url;

        //#if UNITY_EDITOR || UNITY_STANDALONE
        //            url = "file://" + Application.dataPath + "/StreamingAssets/" + filename;
        //#elif UNITY_ANDROID
        //            url = "jar:file://" + Application.dataPath +"/Raw/" +filename;
        //#elif UNITY_IPHONE
        //            url = "file://" + Application.dataPath + "!/assets/" + filename;
        //#endif
        //            //2. 
        //            UnityWebRequest www = UnityWebRequest.Get(url);
        //            //3. 
        //            www.SendWebRequest();
        //            //4.
        //            while(true)
        //            {
        //                if(www.isDone)
        //                    return www.downloadHandler.text;
        //            }
        //        }

        //解析文件 存储到字典
        //private static void BuildMap(string fileContent)
        //{
        //    configMap = new Dictionary<string, string>();
        //    // name=path\r\n

        //    using (StringReader stringReader = new StringReader(fileContent))
        //    {
        //        string line;
        //        while ((line = stringReader.ReadLine()) != null)
        //        {
        //            string[] keyValue = line.Split('=');
        //            configMap.Add(keyValue[0].Replace(".prefab", string.Empty), keyValue[1].Replace(".prefab", string.Empty));
        //        }
        //    }
        //    #region myStringSolution
        //    //string[] string1 = fileContent.Replace("\r\n", "-").Split('-');
        //    //string1 = string1.Take(string1.Count() - 1).ToArray();

        //    //for (int i = 0; i < string1.Length; i++)
        //    //{
        //    //    string[] string2 = string1[i].Split('=');
        //    //    configMap.Add(string2[0].Replace(".prefab",string.Empty), string2[1].Replace(".prefab", string.Empty));
        //    //}
        //    #endregion
        //}

        public static T Load<T>(string name) where T : Object
        {
            string path = configMap[name];
            return Resources.Load<T>(path);
        }
    }
}