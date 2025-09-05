using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NPCData", menuName = "Chat/NPC Data")]
public class NPCData : ScriptableObject
{
    public string npcId;
    public string npcName;
    public Sprite npcAvatar;
    public List<DialogueNode> dialogueTree;
    public DialogueNode initialDialogue;
    [SerializeField] public List<Sprite> dialogueImages;
    private List<DialogueNode> runtimeDialogueTree;
    public SpriteDatabaseSO MissionInfo;

    protected void OnEnable()
    {
        //Create a deep copy of the dialogue tree for runtime
        runtimeDialogueTree = new List<DialogueNode>();
        dialogueImages = new List<Sprite>();
        foreach (var node in dialogueTree)
        {
            DialogueNode runtimeNode = new DialogueNode
            {
                dialogueId = node.dialogueId,
                message = node.message,
                textEffect = node.textEffect,
                requiresInput = node.requiresInput,
                inputType = node.inputType,
                options = node.options,
                expectedAnswer = node.expectedAnswer,
                answerHint = node.answerHint,
                onDialogueComplete = node.onDialogueComplete,
                imageAttachment = node.imageAttachment,
                nextDialogueId = node.nextDialogueId,
                sender = node.sender,
                //senderName = node.senderName,
                //timestamp = node.timestamp,
                customFunction = node.customFunction
            };
            runtimeDialogueTree.Add(runtimeNode);
        }
    }

    public List<DialogueNode> GetDialogueTree()
    {
        return runtimeDialogueTree ?? dialogueTree;
    }
}