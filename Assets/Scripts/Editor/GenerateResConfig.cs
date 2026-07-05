using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;


///<summary>
///生成配置文件类
///</summary>
public class GenerateResConfig : Editor
{
    [MenuItem("Tools/Resources/Generate ResConfig File")]
    public static void Generate()
    {
        //1. 查找
        string[] resFiles = AssetDatabase.FindAssets("t:prefab", new string[] { "Assets/Resources" });
        //2. 对应 name=path
        for (int i = 0; i < resFiles.Length; i++)
        {
            //GUID to Path
            resFiles[i] = AssetDatabase.GUIDToAssetPath(resFiles[i]);

            //单独 获取 name path
            string fileName = Path.GetFileName(resFiles[i]);
            string filePath = resFiles[i].Replace("Assets/Resources/", string.Empty);

            //name = path
            resFiles[i] = fileName + "=" + filePath;

        }
        //3. 写入
        //刷新
        File.WriteAllLines("Assets/StreamingAssets/ConfigMap.txt",resFiles);
        AssetDatabase.Refresh();
        
    }
}
