using UnityEngine;
using System.Collections;

public class Loading : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeInTime = 0.5f;
    [SerializeField] private float fadeOutTime = 0.5f;
    public IEnumerator FadeIn()
    {
        yield return FadeTo(1f, fadeInTime);
    }

    public IEnumerator FadeOut()
    {
        yield return FadeTo(0f, fadeOutTime);
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, t, targetAlpha);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }
}
