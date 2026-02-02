using UnityEngine;
using System.Collections.Generic;

public class WallAnimation : MonoBehaviour
{
    public List<Sprite> animationFrames; // 在Inspector中拖入序列帧图片
    public float frameRate = 60f; // 每秒播放帧数

    private SpriteRenderer spriteRenderer;
    private int currentFrameIndex = 0;
    private float timeSinceLastFrame = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        if (animationFrames == null || animationFrames.Count == 0)
        {
            Debug.LogError("请在Inspector中分配序列帧图片！");
        }
    }

    void Update()
    {
        if (animationFrames == null || animationFrames.Count == 0) return;

        timeSinceLastFrame += Time.deltaTime;
        float frameInterval = 1f / frameRate;

        if (timeSinceLastFrame >= frameInterval)
        {
            timeSinceLastFrame = 0f;
            // 切换到下一帧
            spriteRenderer.sprite = animationFrames[currentFrameIndex];
            currentFrameIndex = (currentFrameIndex + 1) % animationFrames.Count; // 循环播放
        }
    }
}