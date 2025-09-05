using UnityEngine;
using UnityEngine.UI;

public class ControllerSwitcher : MonoBehaviour
{
    public MonoBehaviour controller1; // Assign first controller
    public MonoBehaviour controller2; // Assign second controller
    public Button switchButton; // Assign UI button

    private void Start()
    {
        switchButton.onClick.AddListener(SwitchController);
    }

    void SwitchController()
    {
        controller1.enabled = !controller1.enabled;
        controller2.enabled = !controller2.enabled;
    }
}
