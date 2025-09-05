using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum IconOption
{
    Home,
    Message,
    Profile,
    Shop,
}
public class OptionIcon : MonoBehaviour
{
    public GameObject clickedIcon;
    public GameObject defaultIcon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.GetComponent<Button>().onClick.AddListener(() => { OnClick(); });
    }

    public void OnClick()
    {
        PhoneUIOption.instance.ResetOptionIcon();
        clickedIcon.SetActive(true);
        defaultIcon.SetActive(false);
    }
    public void CloseClickIcon()
    {
        clickedIcon.SetActive(false);
        defaultIcon.SetActive(true);
    }
}
