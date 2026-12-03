using UnityEngine;
using UnityEngine.UI;

// Layar 00 — panel pembuka sebelum pasar dibuka
public class StartPanelUI : MonoBehaviour
{
    CanvasGroup group;
    bool hidden;

    void Start()
    {
        UIKit.EnsureEventSystem();

        var go = new GameObject("Start Panel");
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        canvas.pixelPerfect = true;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(UIKit.ReferenceW, UIKit.ReferenceH);
        scaler.matchWidthOrHeight = 1f;
        go.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)go.transform;
        group = go.AddComponent<CanvasGroup>();

        UIKit.Fullscreen(root, "scrim", Color.black, 0.85f);

        var col = UIKit.Anchored(root, "col", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(120f, 120f), new Vector2(900f, 620f));
        UIKit.Plate(col, "plate", 940, 650, -24, -30, 0.55f);

        UIKit.Label(col, "Sesi 1", 14, UIKit.Faint, 0, 0, 400);
        UIKit.Label(col, "Pasar Nusantara", 72, UIKit.Text, 0, 28, 900, TextAnchor.UpperLeft, true);
        UIKit.Rect(col, "mark", 112, 3, 0, 124, UIKit.Accent);
        UIKit.Label(col, "Lahan kosong di tepi hutan. Bangun pasar tempat roh berdagang.", 20, UIKit.Muted, 0, 156, 620);

        string[,] facts = { { "Energi awal", "40" }, { "Reputasi", "100" }, { "Target pertama", "100" } };
        for (int i = 0; i < facts.GetLength(0); i++)
        {
            float y = 232 + i * 46;
            UIKit.Label(col, facts[i, 0], 15, UIKit.Faint, 0, y, 300);
            UIKit.Label(col, facts[i, 1], 15, UIKit.Text, 400, y, 140, TextAnchor.UpperRight);
            UIKit.Rect(col, "rule", 540, 1, 0, y + 30, UIKit.Rule);
        }

        var start = UIKit.ClickArea(col, "btn-start", 240, 44, 0, 404);
        UIKit.Rect(start.transform, "bg", 240, 44, 0, 0, UIKit.Text, 44f);
        UIKit.Label(start.transform, "Mulai membangun", 16, UIKit.Ground, 0, 12, 240, TextAnchor.UpperCenter, true);
        start.onClick.AddListener(StartSession);

        var back = UIKit.ClickArea(col, "btn-back", 220, 44, 264, 404);
        UIKit.Label(back.transform, "Kembali ke menu", 16, UIKit.Faint, 0, 12, 220);
        back.onClick.AddListener(GameFlow.ToMenu);

        UIKit.Label(root, "Kamera: W A S D geser · scroll zoom · Q / E putar", 13, UIKit.Dim, 120, 1016, 700);
    }

    void StartSession()
    {
        if (GameSession.Instance != null) GameSession.Instance.Begin();
        hidden = true;
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    void Update()
    {
        if (!hidden && GameSession.Instance != null && GameSession.Instance.Started) StartSession();
    }
}
