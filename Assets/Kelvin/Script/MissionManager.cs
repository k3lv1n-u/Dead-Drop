using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public List<NPCData> nPCDialogues;
    public static MissionManager Instance;
    //public List<MissionDatabase> Missions;
    public MissionDatabase currentMission;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }
    public void TutorialMission()
    {
        ChatManager.Instance.RemoveNPC("Аноним");
        ChatManager.Instance.AddNPC(nPCDialogues[0]);
    }
}
