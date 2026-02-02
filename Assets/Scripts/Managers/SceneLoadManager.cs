using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[AutoInitManager(InitOrder = 6)]
public class SceneLoadManager : MonoSingleton<SceneLoadManager>,IManager
{
    // 加载进度回调委托：参数为0~1的加载进度值
    public delegate void LoadProgressCallback(float progress);
    // 进度更新事件，外部订阅即可接收实时进度
    public event LoadProgressCallback OnLoadProgressChanged;
    
    private bool _isLoading = false;

    [Header("加载配置")]
    [Tooltip("进度条平滑过渡的时间系数（越小越快，越大越慢）")]
    public float progressSmoothDuration = 0.3f;

    [Tooltip("最小加载时长（秒）")]
    public float minLoadDuration = 1.5f;

    [Tooltip("每帧最大进度增量（0~1）")]
    public float maxProgressStepPerFrame = 0.02f;

    [Tooltip("启用精确进度模式（更平滑但可能稍慢）")]
    public bool usePreciseProgress = true;
    
    public void LoadSceneAsync(string sceneName, System.Action onCompleted)
    {
        if (!_isLoading) StartCoroutine(LoadSceneCoroutine(sceneName, onCompleted));
        else Debug.LogWarning("当前正在加载别的场景，无法加载更多场景");
    }

    private IEnumerator LoadSceneCoroutine(string sceneName, Action onCompleted)
    {
        _isLoading = true; // 标记为加载中
        float loadStartTime = Time.unscaledTime; //记录加载开始时间（不受时间缩放影响）
        float currentDisplayProgress = 0f; //初始化显示进度为0
        OnLoadProgressChanged?.Invoke(0f); //触发进度为的回调
        AsyncOperation asyncOp = GetAsyncOperation(sceneName);
        if (asyncOp == null) { _isLoading = false; yield break; } //参数错误则终止加载
        asyncOp.allowSceneActivation = false; //暂停场景激活
        
        while (currentDisplayProgress < 1f)
        {
            float realLoadProgress = CalculateRealProgress(asyncOp); //计算Unity真实加载进度
            // 根据模式选择进度计算方式，更新显示进度
            currentDisplayProgress = usePreciseProgress 
                ? CalculatePreciseProgress(currentDisplayProgress,realLoadProgress) 
                : CalculateSimpleProgress(currentDisplayProgress,realLoadProgress);
            OnLoadProgressChanged?.Invoke(currentDisplayProgress); //向外推送最新进度

            //加载完成判定：真实进度100% 且 显示进度接近100%（0.999避免浮点精度问题）
            if (realLoadProgress >= 1f && currentDisplayProgress >= 0.999f) break;
            yield return null; //协程挂起，下一帧继续执行（保证帧同步，不阻塞主线程）
        }
        
        float remainingTime = minLoadDuration - (Time.unscaledTime - loadStartTime);
        if (remainingTime > 0)
        {
            OnLoadProgressChanged?.Invoke(1f); //等待期间保持100%进度显示
            yield return new WaitForSecondsRealtime(remainingTime); //等待剩余时间（不受时间缩放影响）
        }
        
        asyncOp.allowSceneActivation = true; // 允许场景激活，Unity开始执行场景切换
        while (!asyncOp.isDone) { yield return null; } // 等待场景激活完成（异步过程）
        
        yield return new WaitForEndOfFrame(); // 等待当前帧结束，确保场景切换完成
        _isLoading = false; // 标记加载完成
        onCompleted?.Invoke(); // 触发外部加载完成回调（如关闭加载UI、执行后续逻辑）
    }
    
    private float CalculateRealProgress(AsyncOperation asyncOp)
    {
        if (asyncOp.progress >= 0.9f) return 1f; // 认为90%即实际加载完成（资源已加载完毕）
        return Mathf.Clamp01(asyncOp.progress / 0.9f); // 0~0.9映射为0~1，保证进度范围正确
    }
    
    private float CalculatePreciseProgress(float current, float target)
    {
        // 1. 计算平滑因子：根据帧时间和过渡系数，保证不同帧率下平滑度一致
        float smoothFactor = Mathf.Clamp01(Time.unscaledDeltaTime / progressSmoothDuration);
        // 2. 线性插值计算基础新进度
        float newProgress = Mathf.Lerp(current, target, smoothFactor);
        // 3. 动态最大步长：离目标进度越远，单次进度变化越快（更符合视觉体验）
        float distance = Mathf.Abs(target - current);
        float dynamicMaxStep = maxProgressStepPerFrame * (1f + distance * 2f);
        // 4. 限制进度变化幅度，防止跳变
        return Mathf.Clamp(newProgress, current - dynamicMaxStep, current + dynamicMaxStep);
    }
    
    private float CalculateSimpleProgress(float current, float target)
    {
        // 1. 固定步长向目标靠近（防止跳变）
        float newProgress = Mathf.MoveTowards(current, target, maxProgressStepPerFrame);
        // 2. 简单线性插值平滑
        float smoothProgress = Mathf.Lerp(current, newProgress, Time.unscaledDeltaTime / progressSmoothDuration);
        return Mathf.Clamp01(smoothProgress); // 限制0~1
    }
    
    private AsyncOperation GetAsyncOperation(object sceneParam)
    {
        if (sceneParam is string sceneName)
            return SceneManager.LoadSceneAsync(sceneName); // 按名称加载
        else if (sceneParam is int sceneIndex)
            return SceneManager.LoadSceneAsync(sceneIndex); // 按索引加载
        Debug.LogError("场景参数错误！");
        return null;
    }

    public void LoadFirstScene()
    {
        StartCoroutine(DialogUI());
    }
    
    IEnumerator DialogUI()
    {
        UIManager.Instance.OpenUI("DialogPanel", UILayer.Normal);
        UIManager.Instance.OpenUI("CluePanel", UILayer.Normal);
        UIManager.Instance.OpenUI("MapPanel", UILayer.Normal);
        yield return null;
        UIManager.Instance.CloseUI("CluePanel", UILayer.Normal);
        UIManager.Instance.CloseUI("MapPanel", UILayer.Normal);
        MessageBus.Broadcast(new MoveMessage { canMove = false });
        DialogText dialogText = new DialogText();
        dialogText.textAsset = Resources.Load<TextAsset>("Text/FirstDialog");
        dialogText.dialog += () =>
        {
            Debug.Log("DialogEnd");
            AudioManager.Instance.PlayBGM("初始场景");
            MessageBus.Broadcast(new MoveMessage { canMove = true });
        };
        MessageBus.Broadcast(dialogText);
    }
}
