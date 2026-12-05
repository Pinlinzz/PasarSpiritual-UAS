using System.Collections;
using UnityEngine;

// Animasi pop-in / bounce ringan ala DOTween tanpa plugin eksternal
public class TweenJuice : MonoBehaviour
{
    public static float EvaluatePopIn(float t)
    {
        float c = Mathf.Clamp01(t);
        if (c <= 0f) return 0f;
        if (c >= 1f) return 1f;
        // Overshoot ringan (1.12x di ~70%) lalu settle ke 1.0
        float inv = 1f - c;
        return 1f + Mathf.Sin(c * Mathf.PI) * 0.14f * inv * 2f - inv * inv * inv;
    }

    public static void PlayPopIn(Transform target, float duration = 0.28f)
    {
        if (target == null) return;
        var host = target.GetComponent<TweenJuice>();
        if (host == null) host = target.gameObject.AddComponent<TweenJuice>();
        host.StopAllCoroutines();
        host.StartCoroutine(host.PopInRoutine(target, duration));
    }

    IEnumerator PopInRoutine(Transform target, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float s = EvaluatePopIn(elapsed / duration);
            target.localScale = Vector3.one * s;
            yield return null;
        }
        if (target != null) target.localScale = Vector3.one;
    }
}
