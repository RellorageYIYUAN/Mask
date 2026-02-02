using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class ManagerIniter
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitializeManagers()
    {
        List<Type> results = new List<Type>();
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        
        foreach (var assembly in assemblies)
        {
            try
            {
                var types = assembly.GetTypes()
                    .Where(t => typeof(IManager).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                
                results.AddRange(types);
            }
            catch (ReflectionTypeLoadException e)
            {
                Debug.LogWarning($"程序集 {assembly.GetName().Name} 中有类型加载失败: {e.Message}");
            }
        }
        
        // 第二步：按顺序初始化
        foreach (var result in results)
        {
            // 查找Instance静态属性
            var instancePro = result.GetProperty("Instance",
                BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            if (instancePro != null)
            {
                try
                {
                    // 获取Instance属性值 - 这会触发单例的创建
                    var instance = instancePro.GetValue(null);

                    if (instance is IManager manager)
                    {
                        // 调用Init方法
                        manager.InitManager();
                        //Debug.Log($"成功初始化: {type.Name}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"初始化 {result.Name} 失败: {ex.Message}");
                }
            }
        }

    }
    
    
}
