using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Mono单例基类
/// </summary>
/// <typeparam name="T"></typeparam>
public class SingleMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    public static T Instance
    {
        get
        {
            if(instance == null)
            {
                //自动创建空对象并赋予对应脚本
                GameObject obj = new GameObject();
                obj.name = typeof(T).ToString();
                instance = obj.AddComponent<T>();
                //切换场景时不销毁
                DontDestroyOnLoad(obj);
            }
            return instance;
        }
    }
}
