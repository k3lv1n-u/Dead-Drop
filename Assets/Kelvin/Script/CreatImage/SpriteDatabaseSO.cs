using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "SpriteDatabase", menuName = "Sprite System/Database")]
public class SpriteDatabaseSO : ScriptableObject
{
    public List<SpriteData> spriteRecords = new List<SpriteData>();

    public void AddSprite(string name, Vector3 objPos, Vector3 camRot, float camDist, string scene, string path, Sprite sprite)
    {
        spriteRecords.Add(new SpriteData()
        {
            spriteName = name,
            objectPosition = objPos,
            cameraRotation = camRot,
            cameraDistance = camDist,
            sceneName = scene,
            assetPath = path,
            sprite = sprite,
            generationTime = System.DateTime.Now
        });
        Save();
    }

    public void RemoveSprite(string assetPath)
    {
        spriteRecords.RemoveAll(s => s.assetPath == assetPath);
        Save();
    }

    public List<SpriteData> GetSpritesByScene(string sceneName)
    {
        return spriteRecords.FindAll(s => s.sceneName == sceneName);
    }

    private void Save()
    {
#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssetIfDirty(this);
#endif
    }

#if UNITY_EDITOR
    [ContextMenu("Export to JSON")]
    public void ExportToJson()
    {
        string path = EditorUtility.SaveFilePanel("Export Sprite Data", "", "sprite_data", "json");
        if (string.IsNullOrEmpty(path)) return;

        System.IO.File.WriteAllText(path, JsonUtility.ToJson(this, true));
        Debug.Log($"Database exported to {path}");
    }

    [ContextMenu("Clear Database")]
    public void ClearDatabase()
    {
        if (EditorUtility.DisplayDialog("Clear Database",
            "Are you sure you want to clear all sprite records?", "Yes", "No"))
        {
            spriteRecords.Clear();
            Save();
        }
    }
#endif
}