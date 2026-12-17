using UnityEngine;
using UnityEngine.UI;

// Shared night market palette and uGUI components.
public static class UIKit
{
    public static readonly Color Ground = Hex("071B21");
    public static readonly Color Surface = Hex("0D3036");
    public static readonly Color Raised = Hex("215155");
    public static readonly Color Border = Hex("B88B51");
    public static readonly Color Rule = Hex("346268");
    public static readonly Color Text = Hex("FFF1CF");
    public static readonly Color Muted = Hex("DBE6D6");
    public static readonly Color Faint = Hex("B6D3C9");
    public static readonly Color Dim = Hex("9FBFB6");
    public static readonly Color Accent = Hex("FFC563");
    public static readonly Color Negative = Hex("FF896B");

    public const float ReferenceW = 1920f;
    public const float ReferenceH = 1080f;

    static Font display;
    public static Font Display => display ? display : (display = Resources.Load<Font>("Menu/Berkshire"));

    static Texture2D cloth, lotus;

    public static void Ornament(Transform parent, float center, float y, float width)
    {
        if (!lotus) lotus = Resources.Load<Texture2D>("Menu/Lotus");
        var motif = Node(parent, "Lotus", width, width * 112 / 768, center - width / 2, y)
            .gameObject.AddComponent<RawImage>();
        motif.texture = lotus;
        motif.raycastTarget = false;
    }

    // Sample a centered section so the weave stays square on wide panels.
    static void Weave(Image backing, float width, float height, float opacity)
    {
        if (!cloth) cloth = Resources.Load<Texture2D>("Menu/Kawung");
        float side = Mathf.Max(560, Mathf.Max(width, height));
        var fabric = Node(backing.transform, "Kawung", width - 6, height - 6, 3, 3)
            .gameObject.AddComponent<RawImage>();
        fabric.texture = cloth;
        fabric.uvRect = new Rect((1 - width / side) / 2, (1 - height / side) / 2, width / side, height / side);
        fabric.color = new Color(1, 1, 1, opacity);
        fabric.raycastTarget = false;
    }

    public static void Frame(Transform panel, float width, float height)
    {
        Rect(panel, "Shadow", width + 12, height + 12, -6, 1, Ground, 10, .55f);
        Rect(panel, "Brass", width + 4, height + 4, -2, -2, Border, 10);
        var backing = Rect(panel, "Jade", width, height, 0, 0, Surface, 10);
        backing.raycastTarget = true;
        Weave(backing, width, height, 1);
        Rect(panel, "Hem", width - 24, 1, 12, height - 10, Border, 0, .65f);
        Ornament(panel, width / 2, -22, 178);
    }

    public static void Panorama(RectTransform root)
    {
        var image = Node(root, "Pasar malam", 0, 0, 0, 0).gameObject.AddComponent<RawImage>();
        Stretch(image.rectTransform);
        image.rectTransform.pivot = Vector2.one * .5f;
        image.texture = Resources.Load<Texture2D>("Menu/Pasar");
        image.raycastTarget = false;
        var fit = image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio = (float)image.texture.width / image.texture.height;
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }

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
            if (rounded == null) rounded = MakeRounded(14, 5);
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

    // Row-major order in the transparent 3 x 3 MarketIcons atlas.
    public enum Symbol { Coin, Power, Reputation, Wood, Stone, Lantern, Build, Clean, Journal }
    static Texture2D marketIcons;

    public static void Icon(Transform parent, Symbol symbol, float size, float x, float y)
    {
        if (!marketIcons) marketIcons = Resources.Load<Texture2D>("MarketIcons");
        if (!marketIcons) return;
        var image = Node(parent, symbol.ToString(), size, size, x, y).gameObject.AddComponent<RawImage>();
        image.texture = marketIcons;
        int cell = (int)symbol;
        image.uvRect = new UnityEngine.Rect(cell % 3 / 3f, (2 - cell / 3) / 3f, 1f / 3, 1f / 3);
        image.raycastTarget = false;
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
        // Prevent pixel-perfect canvases rounding narrow dividers down to zero.
        if (w == 1) w = 2;
        if (h == 1) h = 2;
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
        t.font = bold && size >= 24 ? Display : Font;
        t.fontSize = size;
        t.color = color;
        t.text = text;
        t.alignment = anchor;
        t.fontStyle = bold && size < 24 ? FontStyle.Bold : FontStyle.Normal;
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
        btn.onClick.AddListener(() => AudioManager.Cue(SfxId.UiClick));
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        if (name != "scrim" && parent.name != "Menu")
            rt.gameObject.AddComponent<MenuHighlight>();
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
        var rim = Rect(parent,name,w,h,x,y,Hex("D8A65D"),5,.46f);
        var img = Rect(rim.transform,"Jade",w-4,h-4,2,2,Hex("09292C"),5,.98f);
        if (w >= 250 && h >= 56) Weave(img,w-4,h-4,.55f);
        return rim;
    }
}
