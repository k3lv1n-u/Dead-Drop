using UnityEngine;
using System.Collections.Generic;

public class ChatManager : MonoBehaviour
{
    public static ChatManager Instance { get; private set; }

    [SerializeField] public ChatPanelUI chatPanelUI;
    [SerializeField] private Transform npcListContent;
    [SerializeField] private GameObject npcAddressPrefab;
    [SerializeField] private ChatHistory chatHistory;

    private Dictionary<string, NPCData> activeNPCs = new Dictionary<string, NPCData>();
    private NPCData currentNPC;
    private DialogueNode currentDialogue;
    private bool isProcessingDialogue;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            chatHistory = GetComponent<ChatHistory>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddNPC(NPCData npcData)
    {
        if (!activeNPCs.ContainsKey(npcData.npcId))
        {
            activeNPCs.Add(npcData.npcId, npcData);
            CreateNPCAddress(npcData);
        }
    }

    public void RemoveNPC(string npcId)
    {
        if (activeNPCs.ContainsKey(npcId))
        {
            activeNPCs.Remove(npcId);
        }
    }

    private void CreateNPCAddress(NPCData npcData)
    {
        GameObject npcAddress = Instantiate(npcAddressPrefab, npcListContent);
        NPCAddressUI addressUI = npcAddress.GetComponent<NPCAddressUI>();
        addressUI.Initialize(npcData, StartChat, ShowChatHistory);
    }
    private void UpdateNPCAddressUI()
    {

    }
    public void StartChat(NPCData npcData)
    {
        currentNPC = npcData;
        currentDialogue = npcData.initialDialogue;
        isProcessingDialogue = false;
        chatPanelUI.ClearChat();
        DisplayMessage();
    }

    private void DisplayMessage()
    {
        if (!isProcessingDialogue)
        {
            isProcessingDialogue = true;
            chatPanelUI.DisplayMessage(currentDialogue, currentNPC, OnMessageComplete);
            //chatHistory.AddMessage(currentNPC.npcId, currentDialogue);
        }
    }

    public void HandleInput(string input)
    {
        if (currentDialogue.requiresInput)
        {
            if (currentDialogue.inputType == InputType.PredefinedAnswer)
            {
                if (input == currentDialogue.expectedAnswer)
                {
                    // Call functions before moving to next dialogue
                    currentDialogue.onDialogueComplete?.Invoke();
                    currentDialogue.customFunction?.Invoke();
                    ProcessNextDialogue();
                }
            }
            else
            {
                // For free-form input, always call functions and proceed
                currentDialogue.onDialogueComplete?.Invoke();
                currentDialogue.customFunction?.Invoke();
                ProcessNextDialogue();
            }
        }
    }

    private void ProcessNextDialogue()
    {
        Debug.Log($"Processing next dialogue. Current ID: {currentDialogue.dialogueId}, Next ID: {currentDialogue.nextDialogueId}");

        if (!string.IsNullOrEmpty(currentDialogue.nextDialogueId))
        {
            DialogueNode nextNode = currentNPC.dialogueTree.Find(d => d.dialogueId == currentDialogue.nextDialogueId);
            Debug.Log($"Found next node: {(nextNode != null ? "Yes" : "No")}");

            if (nextNode != null)
            {
                currentDialogue = nextNode;
                isProcessingDialogue = false;
                DisplayMessage();
            }
        }
    }

    private void OnMessageComplete()
    {
        Debug.Log($"Message complete. RequiresInput: {currentDialogue.requiresInput}");
        currentDialogue.onDialogueComplete?.Invoke();
        currentDialogue.customFunction?.Invoke();
        if (!currentDialogue.requiresInput)
        {
            ProcessNextDialogue();
        }
    }

    public void ShowChatHistory(string npcId)
    {
        List<ChatMessage> history = chatHistory.GetChatHistory(npcId);
        chatPanelUI.DisplayChatHistory(history);
    }
}