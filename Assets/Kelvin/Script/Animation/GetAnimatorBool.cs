using UnityEngine;
using UnityEngine.UI;

public class GetAnimatorBool : MonoBehaviour
{
    public Animator animator;  // Assign in Inspector
    public string boolParameterName = "IsDrone"; // Name of Animator Bool

    void Start()
    {
        this.GetComponent<Button>().onClick.AddListener(GetBoolValue);
    }

    void GetBoolValue()
    {
        bool currentValue = animator.GetBool(boolParameterName);
        animator.SetBool(boolParameterName, !currentValue);
    }
}