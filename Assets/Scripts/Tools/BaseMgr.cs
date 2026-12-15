using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 非Monobehaviour单例模式基类
/// </summary>
/// <typeparam name="T"></typeparam>
public class BaseMgr<T> where T : class,new()
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }
            return instance;
        }
    }
}
