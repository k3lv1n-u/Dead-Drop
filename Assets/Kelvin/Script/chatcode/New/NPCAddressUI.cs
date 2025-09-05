using UnityEngine;
using UnityEngine.UI;
using System;

public class NPCAddressUI : MonoBehaviour
{
    [SerializeField] private Image avatarImage;
    [SerializeField] private Text nameText;
    [SerializeField] private Button chatButton;
    [SerializeField] private Button historyButton;

    private NPCData npcData;
    private Action<NPCData> onChatClick;
    private Action<string> onHistoryClick;

    public void Initialize(NPCData data, Action<NPCData> chatCallback, Action<string> historyCallback)
    {
        npcData = data;
        onChatClick = chatCallback;
        onHistoryClick = historyCallback;

        avatarImage.sprite = data.npcAvatar;
        nameText.text = data.npcName;

        chatButton.onClick.AddListener(() => onChatClick?.Invoke(npcData));
        //historyButton.onClick.AddListener(() => onHistoryClick?.Invoke(npcData.npcId));
    }
}