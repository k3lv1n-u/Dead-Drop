#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class DatabaseViewer : EditorWindow
{
    private SpriteDatabaseSO database;
    private Vector2 scrollPosition;

    [MenuItem("Tools/Sprite Database Viewer")]
    public static void ShowWindow()
    {
        GetWindow<DatabaseViewer>("Sprite Database");
    }

    void OnGUI()
    {
        database = (SpriteDatabaseSO)EditorGUILayout.ObjectField("Database", database, typeof(SpriteDatabaseSO), false);

        if (database == null)
        {
            EditorGUILayout.HelpBox("Assign a SpriteDatabaseSO asset", MessageType.Info);
            return;
        }

        EditorGUILayout.LabelField($"Total Sprites: {database.spriteRecords.Count}", EditorStyles.boldLabel);

        if (GUILayout.Button("Export to JSON"))
        {
            database.ExportToJson();
        }

        if (GUILayout.Button("Clear Database"))
        {
            database.ClearDatabase();
        }

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        foreach (var record in database.spriteRecords)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField($"Name: {record.spriteName}");
            EditorGUILayout.LabelField($"Scene: {record.sceneName}");
            //EditorGUILayout.LabelField($"Position: {record.worldPosition}");
            //EditorGUILayout.LabelField($"Rotation: {record.rotationUsed}");
            EditorGUILayout.LabelField($"Generated: {record.generationTime}");

            Texture2D preview = AssetDatabase.LoadAssetAtPath<Texture2D>(record.assetPath);
            if (preview != null)
            {
                EditorGUILayout.ObjectField("Sprite", preview, typeof(Texture2D), false);
            }

            if (GUILayout.Button("Select in Project"))
            {
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(record.assetPath));
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndScrollView();
    }
}
#endif