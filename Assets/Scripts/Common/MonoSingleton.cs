using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;


namespace Common
{
     ///<summary>
     ///脚本单例类
     ///</summary>
    public class MonoSingleton<T>: MonoBehaviour where T : MonoSingleton<T>
    {
        //public static T instance{ get; private set; }

        //用到就调用
        private static T instance;
        public static T Instance
        {
            get 
            {
                if (instance == null)   //已经有对象了，就不需要再找了 
                {
                    instance = FindObjectOfType<T>();   //寻找 T类 对象
                    if (instance == null)   //没找到T对象 创建物体 T类对象
                    {
                        //instance = new GameObject("Singleton of " + typeof(T)).AddComponent<T>();
                        new GameObject("Singleton of " + typeof(T)).AddComponent<T>();
                        //Awake 对象创建时立即调用
                        //所以 这里不需要instance赋值
                        //所以 init是给 寻找对象 26行 用的
                    }
                    else //找到T类对象 初始化
                    {
                        instance.init();
                    }
                }
                return instance; 
            }
            
        }

        protected void Awake()    //允许管理类 拖拽挂到物体上 给instance赋值
        {
            if (instance == null)
            {
                instance = this as T;
                init();
            }
        }

        public virtual void init()  //初始化 {为什么不在Awake：在Awake的话，执行的是哪个Awake}
        {

        }
    }
}
