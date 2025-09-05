using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ChatMessage
{
    public string npcId;
    public string message;
    public string dialogueId;
    public DateTime timestamp;
    public Sprite attachedImage;
}

public class ChatHistory : MonoBehaviour
{
    private Dictionary<string, List<ChatMessage>> chatHistories = new Dictionary<string, List<ChatMessage>>();

    public void AddMessage(string npcId, DialogueNode dialogue)
    {
        if (!chatHistories.ContainsKey(npcId))
        {
            chatHistories[npcId] = new List<ChatMessage>();
        }
        Sprite sprite = null; 
        if (dialogue.imageAttachment)
        {
            sprite = Sprite.Create(dialogue.imageAttachment, new Rect(0, 0, dialogue.imageAttachment.width, dialogue.imageAttachment.height), Vector2.zero);
        }
        ChatMessage message = new ChatMessage
        {
            npcId = npcId,
            message = dialogue.message,
            dialogueId = dialogue.dialogueId,
            timestamp = DateTime.Now,
            attachedImage = sprite
        };

        chatHistories[npcId].Add(message);
    }

    public List<ChatMessage> GetChatHistory(string npcId)
    {
        return chatHistories.ContainsKey(npcId) ? chatHistories[npcId] : new List<ChatMessage>();
    }

    public void ClearHistory(string npcId)
    {
        if (chatHistories.ContainsKey(npcId))
        {
            chatHistories[npcId].Clear();
        }
    }
}