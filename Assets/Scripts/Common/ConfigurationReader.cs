using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Common
{
    ///<summary>
    ///ÅäÖÃÎÄ¼þ¶ÁÈ¡Æ÷
    ///</summary>
    public class ConfigurationReader
    {
        public static string GetConfigFile(string filename)
        {
            //1. 
            //string url = "file://" + Application.streamingAssetsPath + "/ConfigMap.txt";
            string url;

#if UNITY_EDITOR || UNITY_STANDALONE
            url = "file://" + Application.dataPath + "/StreamingAssets/" + filename;
#elif UNITY_ANDROID
            url = "jar:file://" + Application.dataPath +"/Raw/" +filename;
#elif UNITY_IPHONE
            url = "file://" + Application.dataPath + "!/assets/" + filename;
#endif
            //2. 
            UnityWebRequest www = UnityWebRequest.Get(url);
            //3. 
            www.SendWebRequest();
            //4.
            while (true)
            {
                if (www.isDone)
                    return www.downloadHandler.text;
            }
        }

        public static void Reader(string fileContent,Action<string> handler)
        {
            using (StringReader stringReader = new StringReader(fileContent))
            {
                string line;
                while ((line = stringReader.ReadLine()) != null)
                {
                    handler(line);
                }
            }
        }
    }
}