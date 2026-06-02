using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Common
{
    ///<summary>
    /// [数组工具类]
    ///     > 为Array提供方便的扩展方法/工具函数
    ///</summary>

    public delegate Tkey SelectHandler<T, Tkey>(T t);
    public delegate bool FindHandler<T>(T val);

    public static class ArrayHelper
    {
        public static T Max<T, Tkey>(this T[] array, SelectHandler<T,Tkey> handler)
            where Tkey:IComparable<Tkey>
        {
            T max = array[0];
            foreach(T t in array)
            {
                Tkey temp = handler(max);
                Tkey cur = handler(t);
                int result = temp.CompareTo(cur);
                if(result < 0)
                {
                    max = t;
                }
            }
            return max;
        }
        public static T Min<T, Tkey>(this T[] arr, SelectHandler<T,Tkey> handler)
            where Tkey:IComparable<Tkey>
        {
            T min = arr[0];
            foreach(T t in arr)
            {
                Tkey temp = handler(min);
                Tkey cur = handler(t);
                int result = temp.CompareTo(cur);
                if(result > 0)
                {
                    min = t;
                }
            }
            return min;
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
    }
}