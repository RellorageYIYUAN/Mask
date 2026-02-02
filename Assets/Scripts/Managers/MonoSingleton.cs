using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class AutoInitManagerAttribute : Attribute
{
    public int InitOrder { get; set; } = 0;  // 初始化顺序，数字越小越先初始化，饿汉式单例需继承这个特性
}
[AutoInitManager(InitOrder = 1)]  // 标记这个基类的派生类需要自动初始化
public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<T>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject(typeof(T).Name);
                    _instance = obj.AddComponent<T>();
                    DontDestroyOnLoad(_instance);
                }
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            Init();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
    protected virtual void Init()
    {

    }
}

public interface IManager
{
    public virtual void InitManager()
    {

    }
}


