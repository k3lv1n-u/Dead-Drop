using System;
using UnityEngine;
using UnityEngine.UI;

public class MessageUI : MonoBehaviour
{
    [SerializeField] private Text messageText;
    [SerializeField] private Text SenderName;
    [SerializeField] private Text Time;
    [SerializeField] private Image attachedImage;
    [SerializeField] private TextEffectHandler textEffectHandler;

    private DialogueNode dialogueNode;
    private Action onComplete;
    private bool effectComplete = false;
    private bool canProgress = false;
    [SerializeField] private Image avatarImage;

    [Header("Default Avatars")]
    [SerializeField] private Sprite defaultUserAvatar;  // Set in inspector
    [SerializeField] private Sprite defaultNPCAvatar;   // Set in inspector

    public void Initialize(DialogueNode node, Action callback, NPCData npcData = null)
    {
        dialogueNode = node;

        // Set avatar based on sender
        if (dialogueNode.sender == MessageSender.NPC && npcData != null)
        {
            avatarImage.sprite = npcData.npcAvatar;
            SenderName.text = npcData.npcName;
        }
        else if (dialogueNode.sender == MessageSender.User)
        {
            avatarImage.sprite = defaultUserAvatar;
            SenderName.text = "You";
        }
        else
        {
            avatarImage.sprite = defaultNPCAvatar;
        }
        Time.text = System.DateTime.Now.ToString("HH:mm");
        dialogueNode = node;
        onComplete = callback;
        canProgress = false;
        effectComplete = false;
        
        SetupMessage();
        SetupImage();

        if (dialogueNode.textEffect != TextEffect.None)
        {
            ApplyTextEffect();
        }
        else
        {
            effectComplete = true;
            canProgress = true;
        }
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && ChatManager.Instance.chatPanelUI.isActiveAndEnabled)
        {
            Debug.Log($"Click detected. EffectComplete: {effectComplete}, CanProgress: {canProgress}, RequiresInput: {dialogueNode.requiresInput}");

            if (!effectComplete)
            {
                textEffectHandler.StopEffect();
                messageText.text = dialogueNode.message;
                effectComplete = true;
                canProgress = true;
            }
            else if (canProgress && !dialogueNode.requiresInput)
            {
                Debug.Log("Triggering onComplete callback");
                onComplete?.Invoke();
                canProgress = false;
            }
        }
    }
    private void SetupMessage()
    {
        if (dialogueNode.textEffect == TextEffect.None)
        {
            messageText.text = dialogueNode.message;
        }
    }

    private void SetupImage()
    {
        attachedImage.gameObject.SetActive(dialogueNode.imageAttachment != null);
        if (dialogueNode.imageAttachment != null)
        {
            Sprite sprite = Sprite.Create(dialogueNode.imageAttachment, new Rect(0, 0, dialogueNode.imageAttachment.width, dialogueNode.imageAttachment.height), Vector2.zero);
            
            attachedImage.sprite = sprite;
        }
    }

    private void ApplyTextEffect()
    {
        textEffectHandler.ApplyEffect(dialogueNode.textEffect, dialogueNode.message);
    }
}