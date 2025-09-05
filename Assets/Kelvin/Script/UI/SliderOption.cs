using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderOption : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetValue()
    {
        text.SetText($"{Mathf.RoundToInt(slider.value).ToString()} %");
    }
}
