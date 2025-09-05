using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class ChatPanelUI : MonoBehaviour,IPointerDownHandler
{
    [SerializeField] private Transform messageContainer;
    [SerializeField] private GameObject messagePrefab;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] public InputField inputField;
    [SerializeField] private Text hintText;

    private bool isWaitingForInput = false;

    private void Start()
    {
        inputField.gameObject.SetActive(false);
        hintText.gameObject.SetActive(false);
        inputField.onEndEdit.AddListener(OnInputSubmit);
    }

    public void ClearChat()
    {
        foreach (Transform child in messageContainer)
        {
            Destroy(child.gameObject);
        }
        HideInput();
    }

    //public void DisplayMessage(DialogueNode dialogue, NPCData npc, System.Action onComplete)
    //{
    //    GameObject messageObj = Instantiate(messagePrefab, messageContainer);
    //    MessageUI messageUI = messageObj.GetComponent<MessageUI>();
    //    messageUI.Initialize(dialogue, onComplete);
    //    ScrollToBottom();

    //    if (dialogue.requiresInput)
    //    {
    //        ShowInput(dialogue);
    //    }
    //    else
    //    {
    //        HideInput();
    //    }
    //}
    public void OnPointerDown(PointerEventData eventData)
    {

    }
    private void ShowInput(DialogueNode dialogue)
    {
        isWaitingForInput = true;
        inputField.gameObject.SetActive(true);
        inputField.text = "";

        if (dialogue.inputType == InputType.PredefinedAnswer)
        {
            hintText.text = dialogue.answerHint;
            hintText.gameObject.SetActive(true);
        }
        else
        {
            hintText.gameObject.SetActive(false);
        }
    }

    private void HideInput()
    {
        isWaitingForInput = false;
        inputField.gameObject.SetActive(false);
        hintText.gameObject.SetActive(false);
    }

    public void DisplayMessage(DialogueNode dialogue, NPCData npc, System.Action onComplete)
    {
        GameObject messageObj = Instantiate(messagePrefab, messageContainer);
        MessageUI messageUI = messageObj.GetComponent<MessageUI>();
        messageUI.Initialize(dialogue, onComplete, npc);
        ScrollToBottom();

        if (dialogue.requiresInput)
        {
            ShowInput(dialogue);
        }
        else
        {
            HideInput();
        }
    }

    private void OnInputSubmit(string input)
    {
        if (isWaitingForInput)
        {
            DialogueNode userInputNode = new DialogueNode
            {
                message = input,
                textEffect = TextEffect.None,
                requiresInput = false,
                imageAttachment = null,
                sender = MessageSender.User
            };

            GameObject messageObj = Instantiate(messagePrefab, messageContainer);
            MessageUI messageUI = messageObj.GetComponent<MessageUI>();
            messageUI.Initialize(userInputNode, null, null);  // null for NPCData as it's a user message
            ScrollToBottom();

            ChatManager.Instance.HandleInput(input);
            HideInput();
        }
    }

    public void DisplayChatHistory(List<ChatMessage> history)
    {
        ClearChat();
        foreach (var message in history)
        {
            
            DialogueNode historicalNode = new DialogueNode
            {
                message = message.message,
                imageAttachment = message.attachedImage.texture,
                requiresInput = false,
                textEffect = TextEffect.None
            };

            DisplayMessage(historicalNode, null, null);
        }
    }

    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.normalizedPosition = new Vector2(0, 0);
    }
}