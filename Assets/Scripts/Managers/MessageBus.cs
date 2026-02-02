 using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public static class MessageBus
{
    // 内部通过类型字典存储
    private static readonly Dictionary<Type, List<Delegate>> _handlers = new();
    // 订阅
    public static void Subscribe<T>(Action<T> handler)
    {
        Type type = typeof(T);
        if (!_handlers.TryGetValue(type, out var list))
        {
            list = new List<Delegate>();
            _handlers[type] = list;
            Debug.Log("Subscribed to " + type.Name);
        }
        list.Add(handler);
    }

    // 退订
    public static void Unsubscribe<T>(Action<T> handler)
    {
        Type type = typeof(T);
        if (_handlers.TryGetValue(type, out var list))
        {
            list.Remove(handler);
        }
    }

    // 广播：直接推入具体类型对象
    public static void Broadcast<T>(T message)
    {
        Type type = typeof(T);
        if (_handlers.TryGetValue(type, out var list))
        {
            // 复制副本防止回调中修改列表
            var delegates = list.ToArray();
            foreach (var del in delegates)
            {
                Debug.Log("Broadcast " + type.Name);
                ((Action<T>)del).Invoke(message);
            }
        }
        else
        {
            Debug.Log("Not Broadcast " + type.Name);
        }
    }
}
