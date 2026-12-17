using System.Collections;
using UnityEngine;

// Pop objek dunia memakai coroutine. Panel UI memakai iTween dengan waktu nyata.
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

    const string UiEntrance = "pasar-ui-entrance";
    bool ownsEntrance;
    Vector3 restScale;

    // Pass the layout scale explicitly so reopening mid-tween never shrinks the panel.
    public static void PlayUiPop(RectTransform target, float duration = .2f, float layoutScale = 1f)
    {
        if (!target) return;
        var end = Vector3.one * layoutScale;
        if (!Application.isPlaying || !target.gameObject.activeInHierarchy)
        {
            target.localScale = end;
            return;
        }

        var go = target.gameObject;
        if (!go.TryGetComponent<TweenJuice>(out var host)) host = go.AddComponent<TweenJuice>();
        host.CancelEntrance();
        host.restScale = end;
        if (duration <= 0f)
        {
            target.localScale = end;
            return;
        }

        host.ownsEntrance = true;
        target.localScale = end * .92f;
        iTween.ScaleTo(go, iTween.Hash(
            "name", UiEntrance,
            "scale", end,
            "time", duration,
            "easetype", iTween.EaseType.easeOutBack,
            "ignoretimescale", true,
            "oncomplete", nameof(FinishEntrance)));
    }

    void FinishEntrance() => ownsEntrance = false;

    void CancelEntrance()
    {
        if (!ownsEntrance) return;
        iTween.StopByName(gameObject, UiEntrance);
        transform.localScale = restScale;
        ownsEntrance = false;
    }

    void OnDisable() => CancelEntrance();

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
}
