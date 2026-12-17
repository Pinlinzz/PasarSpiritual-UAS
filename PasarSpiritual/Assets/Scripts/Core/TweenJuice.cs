using System.Collections;
using UnityEngine;

// Animasi pop-in / bounce ringan tanpa plugin eksternal (preserves baseScale)
public class TweenJuice : MonoBehaviour
{
    public static float EvaluatePopIn(float t)
    {
        float c = Mathf.Clamp01(t);
        if (c <= 0f) return 0f;
        if (c >= 1f) return 1f;
        float inv = 1f - c;
        return 1f + Mathf.Sin(c * Mathf.PI) * 0.14f * inv * 2f - inv * inv * inv;
    }

    public static void PlayPopIn(Transform target, float duration = 0.28f)
    {
        if (target == null) return;
        var host = target.GetComponent<TweenJuice>();
        if (host == null) host = target.gameObject.AddComponent<TweenJuice>();
        host.StopAllCoroutines();
        host.StartCoroutine(host.PopInRoutine(target, target.localScale, duration));
    }

    public static void PlayUiPop(RectTransform target, float duration = 0.20f)
    {
        if (target == null) return;
        var host = target.GetComponent<TweenJuice>();
        if (host == null) host = target.gameObject.AddComponent<TweenJuice>();
        host.StopAllCoroutines();
        host.StartCoroutine(host.UiPopRoutine(target, duration));
    }

    IEnumerator PopInRoutine(Transform target, Vector3 baseScale, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float s = EvaluatePopIn(elapsed / duration);
            target.localScale = baseScale * s;
            yield return null;
        }
        if (target != null) target.localScale = baseScale;
    }

    IEnumerator UiPopRoutine(RectTransform target, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(elapsed / duration);
            float s = Mathf.Lerp(0.92f, 1.0f, 1f - (1f - u) * (1f - u));
            target.localScale = Vector3.one * s;
            yield return null;
        }
        if (target != null) target.localScale = Vector3.one;
    }
}
