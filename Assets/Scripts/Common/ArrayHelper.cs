using System;
using System.Collections.Generic;


namespace ARPGDemo.Common
{
    // [委托] 从对象 T 中提取一个字段 TKey
    public delegate TKey SelectHandler<T, TKey>(T t);   // 返回对象的一个字段
    // [委托] 判断对象 T 是否满足某个条件
    public delegate bool FindHandler<T>(T val); // 判断对象val是否满足条件

    /// <summary>
    /// [数组工具类]
    ///     > 为 T[] 提供排序、查找、投影等扩展方法
    ///     > 本质是手动实现 LINQ 的常用方法
    /// </summary>
    public static class ArrayHelper
    {
        // 1.返回最值
        public static T Max<T, TKey>(this T[] array, SelectHandler<T,TKey> handler)
            where TKey:IComparable<TKey>
        {
            T max = array[0];
            foreach(T t in array)
            {
                TKey temp = handler(max);
                TKey cur = handler(t);
                int result = temp.CompareTo(cur);
                if(result < 0)
                {
                    max = t;
                }
            }
            return max;
        }
        public static T Min<T, TKey>(this T[] arr, SelectHandler<T,TKey> handler)
            where TKey:IComparable<TKey>
        {
            T min = arr[0];
            foreach(T t in arr)
            {
                TKey temp = handler(min);
                TKey cur = handler(t);
                int result = temp.CompareTo(cur);
                if(result > 0)
                {
                    min = t;
                }
            }
            return min;
        }

        // 2.查找元素
        public static bool Find<T>(this T[] arr, FindHandler<T> handler, out T result)
        {
            foreach(T t in arr)
            {
                if(handler(t))
                {
                    result = t;
                    return true;
                }
            }
            result = default(T);
            return false;
        }
        public static T[] FindAll<T>(this T[] arr, FindHandler<T> handler)
        {
            List<T> list = new List<T>();
            foreach(T t in arr)
            {
                if(handler(t))
                {
                    list.Add(t);
                }
            }
            return list.ToArray();
        }

        // 3.返回字段数组
        // 作用: 把数组里的对象, 其中一个字段打包成数组返回
        public static TKey[] Select<T, TKey>(this T[] arr, SelectHandler<T,TKey> handle)
        {
            TKey[] keys = new TKey[arr.Length];
            for(int i=0; i<arr.Length; ++i)
            {
                keys[i] = handle(arr[i]);
            }
            return keys;
        }

        // 4.排序
        public static void OrderBy<T, TKey>(this T[] arr, SelectHandler<T, TKey> handle)
            where TKey:IComparable<TKey>
        {
            for(int i=0; i<arr.Length; ++i)
            {
                int idx = i;
                for(int j=i+1; j<arr.Length; ++j)
                {
                    TKey t1 = handle(arr[idx]);
                    TKey t2 = handle(arr[j]);
                    int compare = t2.CompareTo(t1);
                    if (compare < 0)  // 升序: arr[j]小, 往前
                    {
                        idx = j;
                    }
                }

                T temp = arr[i];
                arr[i] = arr[idx];
                arr[idx] = temp;
            }
        }
        public static void OrderByDescending<T, TKey>(this T[] arr, SelectHandler<T, TKey> handle)
            where TKey : IComparable<TKey>
        {
            for (int i = 0; i < arr.Length; ++i)
            {
                int idx = i;
                for (int j = i + 1; j < arr.Length; ++j)
                {
                    TKey t1 = handle(arr[idx]);
                    TKey t2 = handle(arr[j]);
                    int compare = t2.CompareTo(t1); 
                    if (compare > 0)  // 降序: arr[j]大, 往前
                    {
                        idx = j;
                    }
                }

                T temp = arr[i];
                arr[i] = arr[idx];
                arr[idx] = temp;
            }
        }
    }
}