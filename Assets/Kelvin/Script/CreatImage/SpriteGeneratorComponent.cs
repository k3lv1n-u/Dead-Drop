using UnityEngine;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SpriteGeneratorComponent : MonoBehaviour
{
    public Camera renderCamera;
    public SpriteDatabaseSO database;
    public string spriteNamePrefix = "DynamicSprite";
    public string saveFolder = "Assets/Resources/GeneratedSprites/";
    public int resolution = 512;
    public Vector3 cameraRotation = new Vector3(30, -45, 0);
    public float cameraDistance = 5f;
    public bool addToDatabase = true;

    public void GenerateSpriteForObject(GameObject targetObject)
    {
#if UNITY_EDITOR
        if (targetObject == null) return;

        // Store original camera settings
        var originalPos = renderCamera.transform.position;
        var originalRot = renderCamera.transform.rotation;
        var originalClearFlags = renderCamera.clearFlags;
        var originalBgColor = renderCamera.backgroundColor;
        var originalTargetTexture = renderCamera.targetTexture;

        try
        {
            // Configure camera for skybox capture
            renderCamera.clearFlags = CameraClearFlags.Skybox;
            renderCamera.backgroundColor = Color.clear;

            // Position camera
            renderCamera.transform.rotation = Quaternion.Euler(cameraRotation);
            renderCamera.transform.position = targetObject.transform.position - renderCamera.transform.forward * cameraDistance;

            // Create high-quality render texture
            RenderTexture rt = new RenderTexture(resolution, resolution, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 8;
            renderCamera.targetTexture = rt;

            // Force skybox update
            if (RenderSettings.skybox != null)
            {
                DynamicGI.UpdateEnvironment();
            }

            // Render
            renderCamera.Render();

            // Read pixels
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.ARGB32, false);
            RenderTexture.active = rt;
            texture.ReadPixels(new Rect(0, 0, resolution, resolution), 0, 0);
            texture.Apply();

            // Save file
            string path = $"{saveFolder}{spriteNamePrefix}_{targetObject.name}.jpg";
            File.WriteAllBytes(path, texture.EncodeToJPG());

            // Import asset
            AssetDatabase.ImportAsset(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }
        }
        finally
        {
            // Restore original camera settings
            renderCamera.targetTexture = originalTargetTexture;
            renderCamera.clearFlags = originalClearFlags;
            renderCamera.backgroundColor = originalBgColor;
            renderCamera.transform.position = originalPos;
            renderCamera.transform.rotation = originalRot;
            RenderTexture.active = null;
        }
#else
        Debug.LogWarning("Sprite generation only works in Editor mode");
#endif
    }

#if UNITY_EDITOR
    [ContextMenu("Generate Sprite for This Object")]
    private void GenerateForThisObject()
    {
        GenerateSpriteForObject(gameObject);
    }
#endif
}