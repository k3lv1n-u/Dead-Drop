using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class NightVisionEffect : MonoBehaviour
{
    public Material nightVisionMaterial;
    public Texture2D noiseTexture;

    [Range(0, 2)] public float greenIntensity = 1.2f;
    [Range(0, 1)] public float noiseStrength = 0.3f;
    [Range(0, 1)] public float vignetteStrength = 0.4f;
    [Range(0, 3)] public float bloomIntensity = 1.0f;

    void Start()
    {
        if (!nightVisionMaterial)
        {
            Debug.LogError("Night Vision Material not assigned!");
        }
    }

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (nightVisionMaterial != null)
        {
            nightVisionMaterial.SetTexture("_NoiseTex", noiseTexture);
            nightVisionMaterial.SetFloat("_GreenIntensity", greenIntensity);
            nightVisionMaterial.SetFloat("_NoiseStrength", noiseStrength);
            nightVisionMaterial.SetFloat("_VignetteStrength", vignetteStrength);
            nightVisionMaterial.SetFloat("_BloomIntensity", bloomIntensity);

            Graphics.Blit(src, dest, nightVisionMaterial);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
}