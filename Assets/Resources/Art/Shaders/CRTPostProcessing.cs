// 将此脚本挂载到 Camera 上
using UnityEngine;

[ExecuteInEditMode]
public class CRTPostProcessing : MonoBehaviour
{
    [Range(0, 1)] public float effectIntensity = 1f;
    public Material crtMaterial;

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (crtMaterial != null && effectIntensity > 0)
        {
            crtMaterial.SetFloat("_EffectIntensity", effectIntensity);
            Graphics.Blit(source, destination, crtMaterial);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }
}