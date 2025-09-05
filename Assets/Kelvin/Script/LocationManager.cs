using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance { get; private set; }

    [SerializeField] private GameObject exitConfirmationPanel;
    [SerializeField] private Text exitQuestionText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private GameObject multipleExitPanel;
    [SerializeField] private Transform exitButtonContainer;
    [SerializeField] private GameObject exitButtonPrefab;

    private string _pendingSceneName;
    private Dictionary<string, LocationExit> _locationExits = new Dictionary<string, LocationExit>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize UI elements
            exitConfirmationPanel.SetActive(false);
            multipleExitPanel.SetActive(false);

            confirmButton.onClick.AddListener(ConfirmExit);
            cancelButton.onClick.AddListener(CancelExit);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterExit(LocationExit exit)
    {
        if (!_locationExits.ContainsKey(exit.ExitID))
        {
            _locationExits.Add(exit.ExitID, exit);
        }
    }

    public void UnregisterExit(LocationExit exit)
    {
        if (_locationExits.ContainsKey(exit.ExitID))
        {
            _locationExits.Remove(exit.ExitID);
        }
    }

    public void RequestExit(string exitID)
    {
        UIManager.Instance.ShowMapUI();
        //if (_locationExits.TryGetValue(exitID, out LocationExit exit))
        //{
        //    if (exit.ConnectedScenes.Count == 1)
        //    {
        //        // Single exit - show confirmation
        //        _pendingSceneName = exit.ConnectedScenes[0].SceneName;
        //        exitQuestionText.text = exit.ExitQuestion;
        //        exitConfirmationPanel.SetActive(true);
        //    }
        //    else if (exit.ConnectedScenes.Count > 1)
        //    {
        //        // Multiple exits - show selection
        //        ShowMultipleExits(exit);
        //    }
        //}
    }

    private void ShowMultipleExits(LocationExit exit)
    {
        // Clear existing buttons
        foreach (Transform child in exitButtonContainer)
        {
            Destroy(child.gameObject);
        }

        // Create new buttons for each exit option
        foreach (var scene in exit.ConnectedScenes)
        {
            GameObject buttonObj = Instantiate(exitButtonPrefab, exitButtonContainer);
            Button button = buttonObj.GetComponent<Button>();
            TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            buttonText.text = scene.DisplayName; // Assuming ConnectedScenes is a list of SceneData objects
            button.onClick.AddListener(() =>
            {
                _pendingSceneName = scene.SceneName;
                multipleExitPanel.SetActive(false);
                exitQuestionText.text = $"{exit.ExitQuestion} to {scene.DisplayName}?";
                exitConfirmationPanel.SetActive(true);
            });
        }

        multipleExitPanel.SetActive(true);
    }

    private void ConfirmExit()
    {
        exitConfirmationPanel.SetActive(false);
        bl_SceneLoaderManager.LoadScene(_pendingSceneName);
        CancelExit();
        
    }

    public void CancelExit()
    {
        exitConfirmationPanel.SetActive(false);
        _pendingSceneName = null;
    }
    public void GotoLocation(string name)
    {
        exitConfirmationPanel.SetActive(false);
        bl_SceneLoaderManager.LoadScene(name);
        //exitConfirmationPanel.SetActive(false);
        CancelExit();
    }
}