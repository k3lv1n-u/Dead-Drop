using AdvancedPeopleSystem;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShowCharacterEditer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowCharacterCustomer()
    {
        SceneManager.LoadScene("CharacterCustomization", LoadSceneMode.Additive);
        UIManager.Instance.HideChatUI();
    }
}
public class SceneHistoryManager : MonoBehaviour
{
    private static Stack<int> sceneHistory = new Stack<int>();

    public static void LoadSceneWithHistory(string newSceneName)
    {
        // Save current scene to history before loading new one
        sceneHistory.Push(SceneManager.GetActiveScene().buildIndex);
        SceneManager.LoadScene(newSceneName, LoadSceneMode.Additive);
    }

    public static void LoadPreviousScene()
    {
        if (sceneHistory.Count > 0)
        {
            int previousSceneIndex = sceneHistory.Pop();
            SceneManager.LoadScene(previousSceneIndex);
        }
        else
        {
            Debug.LogWarning("No scene history available");
            // Optionally load default/first scene
        }
    }
}
