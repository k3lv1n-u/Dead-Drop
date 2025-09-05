using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TextEffectHandler : MonoBehaviour
{
    private Text textComponent;
    private bool isEffectActive = false;
    private Coroutine currentEffect;

    private void Awake()
    {
        textComponent = GetComponent<Text>();
    }

    public void ApplyEffect(TextEffect effect, string message, float speed = 1f)
    {
        isEffectActive = true;
        if (currentEffect != null)
        {
            StopCoroutine(currentEffect);
        }

        switch (effect)
        {
            case TextEffect.Typewriter:
                currentEffect = StartCoroutine(TypewriterEffect(message, speed));
                break;
            case TextEffect.Fade:
                currentEffect = StartCoroutine(FadeEffect(message, speed));
                break;
            case TextEffect.Shake:
                currentEffect = StartCoroutine(ShakeEffect(message, speed));
                break;
        }
    }

    public void StopEffect()
    {
        if (isEffectActive)
        {
            if (currentEffect != null)
            {
                StopCoroutine(currentEffect);
            }
            textComponent.text = textComponent.text;
            isEffectActive = false;
        }
    }

    private IEnumerator TypewriterEffect(string message, float speed)
    {
        textComponent.text = "";
        foreach (char c in message)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(0.1f / speed);
        }
        isEffectActive = false;
    }

    private IEnumerator FadeEffect(string message, float speed)
    {
        textComponent.text = message;
        Color textColor = textComponent.color;
        textColor.a = 0;
        textComponent.color = textColor;

        while (textColor.a < 1)
        {
            textColor.a += Time.deltaTime * speed;
            textComponent.color = textColor;
            yield return null;
        }
        isEffectActive = false;
    }

    private IEnumerator ShakeEffect(string message, float speed)
    {
        textComponent.text = message;
        Vector3 originalPosition = textComponent.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * speed;
            textComponent.transform.localPosition = originalPosition + Random.insideUnitSphere * 5f;
            yield return null;
        }

        textComponent.transform.localPosition = originalPosition;
        isEffectActive = false;
    }
}