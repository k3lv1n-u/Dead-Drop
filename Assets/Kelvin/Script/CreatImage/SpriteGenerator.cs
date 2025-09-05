#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

public class SpriteGenerator : EditorWindow
{
    private GameObject targetObject;
    private Camera renderCamera;
    private Vector3 cameraRotation = new Vector3(30, -45, 0); // Default isometric angle
    private float cameraDistance = 5f;
    private string spriteName = "NewSprite";
    private string targetFolder = "Assets/Resources/GeneratedSprites/";
    private string loadpath = "GeneratedSprites/";
    private int resolution = 256;
    private bool addToDatabase = true;
    private SpriteDatabaseSO database;

    [MenuItem("Tools/Sprite Generator")]
    public static void ShowWindow()
    {
        GetWindow<SpriteGenerator>("Sprite Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Sprite Generation Settings", EditorStyles.boldLabel);

        targetObject = (GameObject)EditorGUILayout.ObjectField("Target Object", targetObject, typeof(GameObject), true);
        renderCamera = (Camera)EditorGUILayout.ObjectField("Render Camera", renderCamera, typeof(Camera), true);

        cameraRotation = EditorGUILayout.Vector3Field("Camera Rotation", cameraRotation);
        cameraDistance = EditorGUILayout.FloatField("Camera Distance", cameraDistance);

        spriteName = EditorGUILayout.TextField("Sprite Name", spriteName);
        targetFolder = EditorGUILayout.TextField("Target Folder", targetFolder);
        resolution = EditorGUILayout.IntField("Resolution", resolution);

        addToDatabase = EditorGUILayout.Toggle("Add to Database", addToDatabase);
        if (addToDatabase)
        {
            database = (SpriteDatabaseSO)EditorGUILayout.ObjectField("Database", database, typeof(SpriteDatabaseSO), false);
        }

        if (GUILayout.Button("Generate Sprite"))
        {
            GenerateSprite();
        }
    }

    void GenerateSprite()
    {
        string realpath = "";
        if (targetObject == null)
        {
            Debug.LogError("No target object assigned!");
            return;
        }

        if (renderCamera == null)
        {
            Debug.LogError("No render camera assigned!");
            return;
        }

        if (addToDatabase && database == null)
        {
            Debug.LogError("Database is required when 'Add to Database' is enabled!");
            return;
        }

        var originalClearFlags = renderCamera.clearFlags;
        var originalBackgroundColor = renderCamera.backgroundColor;

        // Set camera to clear with skybox
        renderCamera.clearFlags = CameraClearFlags.Skybox;
        renderCamera.backgroundColor = Color.clear;
        // Store original camera transform
        var originalPosition = renderCamera.transform.position;
        var originalRotation = renderCamera.transform.rotation;

        try
        {
            // Position camera relative to object
            renderCamera.transform.rotation = Quaternion.Euler(cameraRotation);
            renderCamera.transform.position = targetObject.transform.position - renderCamera.transform.forward * cameraDistance;

            // Create render texture
            RenderTexture rt = new RenderTexture(resolution, resolution, 24, RenderTextureFormat.ARGB32);
            //RenderTexture rt = new RenderTexture(resolution, resolution, 24);
            rt.antiAliasing = 8;
            renderCamera.targetTexture = rt;

            if (RenderSettings.skybox != null)
            {
                DynamicGI.UpdateEnvironment();
            }
            renderCamera.Render();

            // Create texture
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            RenderTexture.active = rt;
            texture.ReadPixels(new Rect(0, 0, resolution, resolution), 0, 0);
            texture.Apply();

            // Clean up
            renderCamera.targetTexture = null;
            RenderTexture.active = null;
            DestroyImmediate(rt);

            // Ensure directory exists
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Save as PNG
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            string fileName = $"{spriteName}_{targetObject.name}_{sceneName}";
            string path = $"{targetFolder}{fileName}.jpg";
            File.WriteAllBytes(path, texture.EncodeToJPG());
            DestroyImmediate(texture);

            // Import asset and set as sprite
            AssetDatabase.ImportAsset(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }

            // Load the sprite
            Sprite generatedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            realpath = loadpath + fileName;
            Debug.Log(realpath);
            // Add to database if requested
            if (addToDatabase && database != null)
            {
                database.AddSprite(
                    fileName,
                    targetObject.transform.position,
                    cameraRotation,
                    cameraDistance,
                    sceneName,
                    realpath,
                    generatedSprite
                );
            }

            Debug.Log($"Sprite generated at: {path}" + (addToDatabase ? " and added to database" : ""));
        }
        finally
        {
            renderCamera.clearFlags = originalClearFlags;
            renderCamera.backgroundColor = originalBackgroundColor;
            // Restore original camera transform
            renderCamera.transform.position = originalPosition;
            renderCamera.transform.rotation = originalRotation;
        }
    }
}
#endif