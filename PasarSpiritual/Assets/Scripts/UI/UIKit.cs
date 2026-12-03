using UnityEngine;
using UnityEngine.UI;

// Token + helper uGUI sesuai Referensi/UI-Design-System.md (true-black flat)
public static class UIKit
{
    public static readonly Color Ground = Hex("000000");
    public static readonly Color Surface = Hex("111111");
    public static readonly Color Raised = Hex("2a2a2a");
    public static readonly Color Border = Hex("1a1a1a");
    public static readonly Color Rule = Hex("161616");
    public static readonly Color Text = Hex("ffffff");
    public static readonly Color Muted = Hex("b4b4b4");
    public static readonly Color Faint = Hex("949494");
    public static readonly Color Dim = Hex("6b6b6b");
    public static readonly Color Accent = Hex("f2b33d");
    public static readonly Color Negative = Hex("e5484d");

    public const float ReferenceW = 1920f;
    public const float ReferenceH = 1080f;

    static Font font;
    static Sprite rounded;
    static Sprite pill;

    public static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out var c);
        return c;
    }

    public static Font Font
    {
        get
        {
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }
    }

    // 9-slice rounded rect supaya panel punya radius tanpa import sprite
    public static Sprite Rounded
    {
        get
        {
            if (rounded == null) rounded = MakeRounded(24, 10);
            return rounded;
        }
    }

    // ponytail: satu sprite 9-slice, ganti kalau butuh radius beda per elemen
    public static Sprite Pill
    {
        get
        {
            if (pill == null) pill = MakeRounded(48, 23);
            return pill;
        }
    }

    static Sprite MakeRounded(int size, int radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = 0f, dy = 0f;
                if (x < radius) dx = radius - x; else if (x > size - 1 - radius) dx = x - (size - 1 - radius);
                if (y < radius) dy = radius - y; else if (y > size - 1 - radius) dy = y - (size - 1 - radius);
                bool inside = dx * dx + dy * dy <= radius * radius + 0.5f;
                px[y * size + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    public static RectTransform Node(Transform parent, string name, float w, float h, float x, float y)
    {
        return Anchored(parent, name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(w, h));
    }

    // penuhi parent apa pun ukurannya (bukan ukuran kaku 1920x1080)
    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // anchor/pivot eksplisit supaya tetap rapi di rasio layar apa pun
    public static RectTransform Anchored(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static Image Rect(Transform parent, string name, float w, float h, float x, float y, Color color, float radius = 0f, float alpha = 1f)
    {
        var rt = Node(parent, name, w, h, x, y);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(color.r, color.g, color.b, alpha);
        img.raycastTarget = false;
        if (radius > 0f)
        {
            img.sprite = radius >= 40f ? Pill : Rounded;
            img.type = Image.Type.Sliced;
        }
        return img;
    }

    public static Text Label(Transform parent, string text, int size, Color color, float x, float y, float w, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = false)
    {
        var rt = Node(parent, "label-" + text, w, size * 1.35f, x, y);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = Font;
        t.fontSize = size;
        t.color = color;
        t.text = text;
        t.alignment = anchor;
        t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    public static Button ClickArea(Transform parent, string name, float w, float h, float x, float y)
    {
        var rt = Node(parent, name, w, h, x, y);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0f);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        return btn;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<UnityEngine.EventSystems.EventSystem>();
        go.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    // scrim/panel latar: penuhi layar apa pun rasionya
    public static Image Fullscreen(Transform parent, string name, Color color, float alpha)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var img = go.AddComponent<Image>();
        img.color = new Color(color.r, color.g, color.b, alpha);
        img.raycastTarget = false;
        return img;
    }

    // plat gelap di belakang teks supaya kebaca di atas terrain terang
    public static Image Plate(Transform parent, string name, float w, float h, float x, float y, float alpha = 0.72f)
    {
        var img = Rect(parent, name, w, h, x, y, Color.black, 20f, alpha);
        return img;
    }
}
