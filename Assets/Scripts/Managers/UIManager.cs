using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

/// <summary>
/// UI 层级枚举 ―― 定义 UI 的显示层次结构
/// 从下到上依次为：背景层 → 普通层 → 弹窗层 → 提示层 → 加载层
/// </summary>
public enum UILayer
{
    /// <summary>
    /// 背景层（最底层），用于展示静态背景、装饰图、全局底图等。
    /// </summary>
    Background,

    /// <summary>
    /// 普通层，用于显示主界面、菜单、面板等常规 UI。
    /// </summary>
    Normal,

    /// <summary>
    /// 弹窗层，用于显示对话框、确认框、设置窗口等覆盖普通界面的 UI。
    /// </summary>
    Popup,

    /// <summary>
    /// 提示层，用于临时性提示，例如飘字提示、气泡提示、系统提示等。
    /// </summary>
    Tips,

    /// <summary>
    /// 加载层（最上层），用于显示加载界面、遮罩、进度条等。
    /// </summary>
    Loading,
    /// <summary>
    /// 其他，不属于这几个层级（比如World Canvas）
    /// </summary>
    Other
}


[AutoInitManager(InitOrder = 4)]
public class UIManager : MonoSingleton<UIManager>,IManager
{
    [Header("UI配置")]
    [SerializeField] private Vector2 referenceResolution = new Vector2(1920, 1080);
    [SerializeField] private float matchWidthOrHeight = 0.5f;
    //路径
    private string UIPath = "Prefabs/UI";
    //层级
    private Transform backgroundLayer;
    private Transform normalLayer;
    private Transform popupLayer;
    private Transform tipsLayer;
    private Transform loadingLayer;
    private Canvas uiRootCanvas;
    // 储存系统
    private Dictionary<string, GameObject> uIPrefabs = new(); // UI预制体
    private Dictionary<string, GameObject> activeUIs = new(); // 当前活跃的UI\
    public int ActiveUICount => activeUIs.Count;
    private Dictionary<string, GameObject> closeUIs = new(); // 隐藏的UI
    public CanvasScaler RootCanvasScaler { get; private set; }
    
    public void InitManager()
    {
        if (uiRootCanvas != null) return;

        CreateUIRoot();
        LoadUI();
    }
    #region 层级

    private void CreateUIRoot()
    {
        GameObject rootCanvas = new GameObject("UIRoot");
        rootCanvas.layer = LayerMask.NameToLayer("UI");
        rootCanvas.transform.SetParent(transform, false);

        uiRootCanvas = rootCanvas.AddComponent<Canvas>();
        uiRootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        rootCanvas.AddComponent<GraphicRaycaster>();

        RootCanvasScaler = rootCanvas.AddComponent<CanvasScaler>();
        RootCanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        RootCanvasScaler.referenceResolution = referenceResolution;
        RootCanvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        RootCanvasScaler.matchWidthOrHeight = matchWidthOrHeight;

        // 创建五个层级
        backgroundLayer = CreateLayer("BackgroundLayer", rootCanvas.transform, 0);
        normalLayer = CreateLayer("NormalLayer", rootCanvas.transform, 100);
        popupLayer = CreateLayer("PopupLayer", rootCanvas.transform, 200);
        tipsLayer = CreateLayer("TipsLayer", rootCanvas.transform, 300);
        loadingLayer = CreateLayer("LoadingLayer", rootCanvas.transform, 400);

        // ===== 自动创建 EventSystem =====
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(rootCanvas.transform, false);
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }
    private Transform CreateLayer(string name, Transform parent, int order)
    {
        GameObject layer = new GameObject(name);
        layer.transform.SetParent(parent, false);

        RectTransform rect = layer.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;

        Canvas layerCanvas = layer.AddComponent<Canvas>();
        layerCanvas.overrideSorting = true;
        layerCanvas.sortingOrder = order;
        layerCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        layer.AddComponent<CanvasGroup>();
        layer.AddComponent<GraphicRaycaster>();
        return layer.transform;
    }
    private Transform GetLayerTransform(UILayer layerType)
    {
        return layerType switch
        {
            UILayer.Background => backgroundLayer,
            UILayer.Normal => normalLayer,
            UILayer.Popup => popupLayer,
            UILayer.Tips => tipsLayer,
            UILayer.Loading => loadingLayer,
            UILayer.Other => null,
            _ => normalLayer
        };
    }
    #endregion

    #region 增减UI元素

    public void OpenUI(string UIName,UILayer layer)
    {
        if (string.IsNullOrEmpty(UIName))
        {
            Debug.LogError("UI名称为空");
            return;
        }

        if (closeUIs.ContainsKey(UIName))
        {
            GameObject gameObject =  closeUIs[UIName];
            gameObject.SetActive(true);
            activeUIs.Add(UIName,gameObject);
            closeUIs.Remove(UIName);
            return;
        }

        if (uIPrefabs.ContainsKey(UIName))
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>(UIPath+"/"+UIName),GetLayerTransform(layer));
            activeUIs.Add(UIName,obj);
        }
        else
        {
            Debug.LogError($"没有{UIName}这个UI");
        }
    }
    public void CloseUI(string UIName,UILayer layer)
    {
        if (string.IsNullOrEmpty(UIName))
        {
            Debug.LogError("UI名称为空");
            return;
        }

        if (activeUIs.ContainsKey(UIName))
        {
            GameObject obj = activeUIs[UIName];
            activeUIs.Remove(UIName);
            closeUIs.Add(UIName,obj);
            obj.SetActive(false);
            Debug.Log($"关闭{UIName}");
        }
        else
        {
            Debug.LogError($"{UIName}不活跃");
        }
    }

    public void CloseAllUI()
    {   
        string[] keys = activeUIs.Keys.ToArray();
        foreach (var key in keys)
        {
            CloseUI(key, UILayer.Normal);
        }
    }
    
    public bool IsUIOpen(string UIName)
    {
        if (string.IsNullOrEmpty(UIName))
        {
            Debug.LogError("UI名称为空");
            return false;
        }
        return activeUIs.ContainsKey(UIName);
    }
    #endregion

    #region 加载UI

    private void LoadUI()
    {
        var UIs = Resources.LoadAll<GameObject>(UIPath);
        if (UIs.Length == 0)
        {
            Debug.LogWarning($"{UIPath}没有UI预制体");
            return;
        }
        foreach (var ui in UIs)
        {
            if (!uIPrefabs.ContainsKey(ui.name))
            {
                Debug.Log($"加载{UIPath}（UI）预制体");
                uIPrefabs.Add(ui.name, ui);
            }
        }
    }

    #endregion

    #region 特殊

    public GameObject FindUI(string UIName)
    {
        return activeUIs.ContainsKey(UIName) ? activeUIs[UIName] : null;
    }

    #endregion
}
