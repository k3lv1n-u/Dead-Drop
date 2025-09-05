using UnityEngine;
using UnityEngine.UI;

public class AvatarExample : MonoBehaviour
{
    public StaticAvatarCapture avatarCapture;
    public Transform characterTransform;
    public Image uiAvatarDisplay;

    void Start()
    {
        uiAvatarDisplay = GameManager.Instance.UserInterface.avatarImage;
        // Capture immediately on start
    }

    public void UpdateAvatar()
    {
        Sprite newAvatar = avatarCapture.CaptureAvatar(characterTransform);
        uiAvatarDisplay.sprite = newAvatar;

        // Optional: save to file
        avatarCapture.SaveAvatar(newAvatar);
    }

    // Call this when character changes appearance
    public void OnCharacterChanged()
    {
        UpdateAvatar();
    }
}