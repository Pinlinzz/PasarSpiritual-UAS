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
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)go.transform;
        group = go.AddComponent<CanvasGroup>();

        UIKit.Panorama(root);
        UIKit.Fullscreen(root, "Dusk", UIKit.Ground, .42f);
        var modal = UIKit.Anchored(root, "intro-modal", new Vector2(.31f,.5f),
            Vector2.one * .5f, Vector2.zero, new Vector2(650, 676));
        UIKit.Frame(modal, 650, 676);
        UIKit.Label(modal, "PASAR NUSANTARA", 17, UIKit.Accent, 48, 53, 554, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "Malam Pertama", 62, UIKit.Text, 0, 88, 650, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "Dirikan stan sesaji, batik, dan dupa.", 23, UIKit.Muted, 0, 196, 650, TextAnchor.UpperCenter);
        UIKit.Label(modal, "Hias pasar untuk menarik roh Nusantara.", 23, UIKit.Muted, 0, 230, 650, TextAnchor.UpperCenter);
        UIKit.Rect(modal, "Rule", 518, 1, 66, 294, UIKit.Rule);
        UIKit.Label(modal, "Energi awal", 20, UIKit.Faint, 72, 321, 215, TextAnchor.UpperCenter);
        UIKit.Label(modal, "Target pertama", 20, UIKit.Faint, 363, 321, 215, TextAnchor.UpperCenter);
        UIKit.Label(modal, "40", 52, UIKit.Text, 72, 348, 215, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "100", 52, UIKit.Accent, 363, 348, 215, TextAnchor.UpperCenter, true);
        UIKit.Rect(modal, "Divider", 1, 74, 325, 327, UIKit.Rule);
        UIKit.Rect(modal, "Rule", 518, 1, 66, 433, UIKit.Rule);
        var start = UIKit.ClickArea(modal, "btn-start", 380, 70, 135, 482);
        UIKit.Rect(start.transform, "bg", 380, 70, 0, 0, UIKit.Accent, 10);
        UIKit.Label(start.transform, "Buka Pasar", 32, UIKit.Ground, 0, 11, 380, TextAnchor.MiddleCenter, true);
        start.onClick.AddListener(StartSession);
        var back = UIKit.ClickArea(modal, "btn-back", 300, 56, 175, 568);
        UIKit.Label(back.transform, "Kembali ke menu", 20, UIKit.Muted, 0, 14, 300, TextAnchor.UpperCenter);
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
