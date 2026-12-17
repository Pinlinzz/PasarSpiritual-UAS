using UnityEngine;

// Teks melayang sederhana (+2) saat roh membeli.
public class FloatingText : MonoBehaviour
{
    float life = 1.1f;

    public static void Show(Vector3 pos, string text)
    {
        var go = new GameObject("float");
        go.transform.position = pos;
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.fontSize = 48;
        tm.characterSize = 0.06f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = UIKit.Accent;
        tm.fontStyle = FontStyle.Bold;
        go.AddComponent<FloatingText>();
    }

    void Update()
    {
        life -= Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, life * 4f);
        transform.position += Vector3.up * (0.9f * Time.deltaTime);
        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        if (life <= 0f) Destroy(gameObject);
    }
}
