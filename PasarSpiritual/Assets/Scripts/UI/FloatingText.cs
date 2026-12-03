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
        tm.color = new Color(0.95f, 0.70f, 0.24f);
        go.AddComponent<FloatingText>();
    }

    void Update()
    {
        life -= Time.deltaTime;
        transform.position += Vector3.up * (0.9f * Time.deltaTime);
        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        if (life <= 0f) Destroy(gameObject);
    }
}
