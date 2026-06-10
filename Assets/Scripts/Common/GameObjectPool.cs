using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    ///<summary>
    /// [对象池]
    ///     > 减少 Instantiate 和 Destroy 带来的 "垃圾回收开销"
    ///</summary>
    public class GameObjectPool : MonoSingleton<GameObjectPool>
    {
        private Dictionary<string, List<GameObject>> cache = new Dictionary<string, List<GameObject>>();

        public GameObject CreateGameObject(string key, GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (!cache.ContainsKey(key))
            {
                cache.Add(key, new List<GameObject>());
            }

            List<GameObject> list = cache[key];
            foreach(GameObject temp in list)
            {
                if(!temp.activeSelf)
                {
                    temp.transform.position = position;
                    temp.transform.rotation = rotation;
                    temp.SetActive(true);
                    return temp;
                }
            }

            GameObject go;
            Debug.Log("[对象池] 无闲置游戏对象, 生成新的游戏对象");
            go = Instantiate(prefab, position, rotation);
            list.Add(go);
            return go;
        }

        public void CollectGameObject(GameObject go)
        {
            go.SetActive(false);
            go.transform.SetParent(this.transform);
        }
        public void CollectGameObject(GameObject go, float daley)
        {
            StartCoroutine(CollectDaley(go, daley));
        }
        private IEnumerator CollectDaley(GameObject go, float daley)
        {
            yield return new WaitForSeconds(daley);
            CollectGameObject(go);
        }


        public void ClearKey(string key)
        {
            if (!cache.ContainsKey(key)) return;

            List<GameObject> list = cache[key];
            foreach(GameObject go in list)
            {
                Destroy(go);
            }
            cache.Remove(key);
        }
        public void ClearAll()
        {
            foreach(string key in cache.Keys)
            {
                ClearKey(key);
            }
            cache.Clear();
        }
    }
}