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

        var oboroBg = new Color(0.055f, 0.082f, 0.063f, 0.85f);
        var oboroPanel = new Color(0.067f, 0.098f, 0.075f, 0.95f);
        var oboroGold = new Color(0.85f, 0.72f, 0.45f, 1f);
        var oboroCream = new Color(0.88f, 0.85f, 0.76f, 1f);

        UIKit.Fullscreen(root, "scrim", oboroBg, 0.85f);

        var modal = UIKit.Anchored(root, "intro-modal", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(800f, 520f));
        UIKit.Rect(modal, "bg", 800, 520, 0, 0, oboroPanel, 16f).raycastTarget = true;

        UIKit.Label(modal, "P A S A R   S P I R I T U A L", 34, oboroGold, 50, 48, 700, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "-  Pasar Nusantara  -", 18, oboroCream, 100, 102, 600, TextAnchor.UpperCenter);
        UIKit.Rect(modal, "rule", 640, 1, 80, 146, oboroGold);

        UIKit.Label(modal, "Energi Awal: 40   →   Target Pertama: 100", 18, oboroGold, 50, 184, 700, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "Bangun stan sesaji, batik, dan dupa. Hias pasar agar roh Nusantara datang.", 15, oboroCream, 50, 232, 700, TextAnchor.UpperCenter);
        UIKit.Label(modal, "Klik kiri pasang · T putar · Klik kanan jual · Klik roh untuk dialog", 13, UIKit.Dim, 50, 270, 700, TextAnchor.UpperCenter);

        var start = UIKit.ClickArea(modal, "btn-start", 280, 52, 260, 350);
        UIKit.Rect(start.transform, "bg", 280, 52, 0, 0, oboroGold, 26f);
        UIKit.Label(start.transform, "Mulai Bermain", 16, oboroBg, 0, 15, 280, TextAnchor.UpperCenter, true);
        start.onClick.AddListener(StartSession);

        var back = UIKit.ClickArea(modal, "btn-back", 220, 36, 290, 424);
        UIKit.Label(back.transform, "Kembali ke menu", 14, UIKit.Faint, 0, 8, 220, TextAnchor.UpperCenter);
        back.onClick.AddListener(GameFlow.ToMenu);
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
