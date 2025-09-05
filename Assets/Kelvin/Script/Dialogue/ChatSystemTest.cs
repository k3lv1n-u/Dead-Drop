using UnityEditor;
using UnityEngine;

public class ChatSystemTest : MonoBehaviour
{
    [SerializeField] private NPCData[] testNPCs;
    public SpriteDatabaseSO MissionInfo;
    private void Start()
    {
        foreach (var npc in testNPCs)
        {
            ChatManager.Instance.AddNPC(npc);
        }
    }

    // Optional: Add test NPCs at runtime
    public void AddTestNPC(NPCData npcData)
    {
        ChatManager.Instance.AddNPC(npcData);
    }

    // Optional: Remove test NPCs at runtime
    public void RemoveTestNPC(string npcId)
    {
        ChatManager.Instance.RemoveNPC(npcId);
    }
}