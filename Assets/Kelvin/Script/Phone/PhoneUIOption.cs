using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PhoneUIOption : MonoBehaviour
{
    public static PhoneUIOption instance;
    public GameObject phonePanel;
    public GameObject messagePanel;
    public GameObject profilePanel;
    public GameObject shopPanel;
    public OptionIcon[] optionIcons;
    public Text time;
    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DateTime currentTime = DateTime.Now;
        int hour = currentTime.Hour;
        int minute = currentTime.Minute;
        string formattedTime = string.Format("{0:D2}:{1:D2}", hour, minute);
        time.text = formattedTime;
    }
    public void ViewFirstPhonePanel()
    {
        phonePanel.SetActive(true);
    }
    public void ResetOptionIcon()
    {
        foreach (OptionIcon icon in optionIcons)
        {
            icon.CloseClickIcon();
        }
    }
    public void ResetOptionPanel()
    {
        messagePanel.SetActive(false);
        profilePanel.SetActive(false);
        shopPanel.SetActive(false);
    }
    public void ViewMessage()
    {
        ResetOptionPanel();
        messagePanel.SetActive(true);
    }
    public void ViewShop()
    {
        ResetOptionPanel();
        shopPanel.SetActive(true);
    }
    public void ViewProfile()
    {
        ResetOptionPanel();
        profilePanel.SetActive(true);
    }
    public void CloseMessagePanel()
    {

    }
}
