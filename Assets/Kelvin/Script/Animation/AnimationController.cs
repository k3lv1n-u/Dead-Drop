using UnityEngine;
using UnityEngine.UI; // For UI Button

public class AnimationController : MonoBehaviour
{
    public Animator animator; // Reference to the Animator
    public Button uiButton;   // Reference to the UI Button
    public string boolParameterName; // Name of the bool parameter

    private void Start()
    {
        Debug.Log("Start method executed");
       // uiButton.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        Debug.Log("Button Clicked");
        bool currentState = animator.GetBool(boolParameterName);
        animator.SetBool(boolParameterName, !currentState); // Toggle the bool parameter
        Debug.Log("Current State: " + currentState);
        Debug.Log("New State: " + animator.GetBool(boolParameterName));
    }
}
