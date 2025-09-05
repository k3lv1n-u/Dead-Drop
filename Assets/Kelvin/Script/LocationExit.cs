using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SceneData
{
    public string SceneName;
    public string DisplayName;
}

public class LocationExit : MonoBehaviour
{
    //public LayerMask layerMask;
    public string ExitID;
    public string ExitQuestion = "Do you want to exit to {0}?";
    public List<SceneData> ConnectedScenes = new List<SceneData>();

    private void Awake()
    {
        LocationManager.Instance.RegisterExit(this);
    }

    private void OnDestroy()
    {
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.UnregisterExit(this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject.layer != LayerMask.NameToLayer("HeadTrack"))
        {
            print("dasdfasfdf");
            LocationManager.Instance.RequestExit(ExitID);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        print($"Exit: {other.name}");
        if (other.CompareTag("Player") && other.gameObject.layer != LayerMask.NameToLayer("HeadTrack"))
        {
            //LocationManager.Instance.CancelExit();
            UIManager.Instance.HideMapUI();
        }
    }
}