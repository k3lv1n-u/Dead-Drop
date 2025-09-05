using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class CameraEffect : MonoBehaviour
{
    public Camera maincamera;
    public PostProcessVolume postProcess;
    public GameObject door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        postProcess.profile.TryGetSettings(out ColorGrading outSetting);
        outSetting.saturation.value = -100f;
        outSetting.colorFilter.value = new Color(84 / 255f, 84 / 255f, 84 / 255f);
    }
    IEnumerator ChangeOriginalColor()
    {
        postProcess.profile.TryGetSettings(out ColorGrading outSetting);
        for (int i = 0; i < 100; i++)
        {
            outSetting.saturation.value += 1f;
            outSetting.colorFilter.value = Color.Lerp(new Color(157 / 255f, 157 / 255f, 157 / 255f),Color.white, i / 100f);
            yield return null;
        }
        
    }
    IEnumerator EffectBulr()
    {
        postProcess.profile.TryGetSettings(out DepthOfField outSetting);
        postProcess.profile.TryGetSettings(out ColorGrading outSetting1);
        for (int i = 0; i < 50; i++)
        {
            outSetting.focalLength.value += 46f/50f;
            outSetting1.colorFilter.value = Color.Lerp(Color.white, new Color(198 / 255f, 198 / 255f, 198 / 255f), i/50f);
            yield return null;
        }
    }
    IEnumerator BlackWhiteColorScale()
    {
        postProcess.profile.TryGetSettings(out ColorGrading outSetting);
        for (int i = 0; i < 250; i++)
        {
            outSetting.colorFilter.value = Color.Lerp(new Color(84 / 255f, 84 / 255f, 84 / 255f), new Color(157 / 255f, 157 / 255f, 157 / 255f), i / 250f);
            yield return null;
        }
    }
    public void ChangeBlackWhiteColoerScale()
    {
        StartCoroutine(BlackWhiteColorScale());
    }
    public void ChangeBulrEffect()
    {
        StartCoroutine(EffectBulr());
    }
    public void ChangeOriginalColors()
    {
        StartCoroutine(ChangeOriginalColor());
    }
    public void FirstOptional()
    {
        PhoneUIOption.instance.ViewFirstPhonePanel();
    }
    public void OpenDoor()
    {
        door.GetComponent<Animation>().Play("OpenDoor");
    }
}
