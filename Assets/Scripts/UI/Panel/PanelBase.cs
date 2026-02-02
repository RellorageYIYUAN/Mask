using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelBase : MonoBehaviour
{
    private Image image;
    [Header("动画选项")] public bool isSlide;
    [Header("组件引用")]
    [SerializeField] private RectTransform panelTransform;
    [SerializeField] protected CanvasGroup canvasGroup;
    
    [Header("动画设置")]
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private float hiddenY = 1000f;
    
    private Vector2 targetPosition;
    private float targetAlpha;
    private Coroutine animationCoroutine;
    
    protected virtual void Start()
    {
        panelTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (isSlide)
        {
            panelTransform.anchoredPosition = new Vector2(0, hiddenY);
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        // 初始状态
        ShowPanel();
    }

    protected virtual void OnEnable()
    {
        
        if (isSlide)
        {
            panelTransform.anchoredPosition = new Vector2(0, hiddenY);
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        // 初始状态
        ShowPanel();
    }

    protected virtual void OnDisable()
    {
        HidePanel();
    }

    public void ShowPanel()
    {
        if (isSlide)
        {
            if (animationCoroutine != null)
                StopCoroutine(animationCoroutine);
        
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        
            animationCoroutine = StartCoroutine(AnimatePanel(
                new Vector2(0, hiddenY),
                Vector2.zero,
                0f,
                1f
            ));
        }
        else
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
    }
    
    public void HidePanel()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);
        
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // animationCoroutine = StartCoroutine(AnimatePanel(
        //     Vector2.zero,
        //     new Vector2(0, hiddenY),
        //     1f,
        //     0f
        // ));
    }
    
    private IEnumerator AnimatePanel(
        Vector2 startPos, 
        Vector2 endPos, 
        float startAlpha, 
        float endAlpha)
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / slideDuration;
            
            // 使用平滑的插值
            float smoothT = Mathf.SmoothStep(0, 1, t);
            
            // 同时动画位置和透明度
            panelTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, smoothT);
            
            yield return null;
        }
        panelTransform.anchoredPosition = endPos;
        canvasGroup.alpha = endAlpha;
        animationCoroutine = null;
    }
}
