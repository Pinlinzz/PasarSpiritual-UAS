using UnityEngine;
using UnityEngine.UI;

// Layar 00 — Latar belakang cerita (Step 1) -> Instruksi awal & Mulai Bermain (Step 2)
public class StartPanelUI : MonoBehaviour
{
    CanvasGroup group;
    GameObject loreStepGo;
    GameObject introStepGo;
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

        UIKit.Label(modal, "P A S A R   S P I R I T U A L", 34, oboroGold, 50, 44, 700, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "-  The Last Lantern  -", 18, oboroCream, 100, 98, 600, TextAnchor.UpperCenter);
        UIKit.Rect(modal, "rule", 640, 1, 80, 140, oboroGold);

        // Step 1: Latar Belakang Cerita (ditampilkan lebih dulu sebelum instruksi Energi Awal)
        loreStepGo = new GameObject("step-lore", typeof(RectTransform));
        loreStepGo.transform.SetParent(modal, false);
        UIKit.Stretch((RectTransform)loreStepGo.transform);

        var loreText = UIKit.Label(loreStepGo.transform,
            "Dahulu kala, di persimpangan alam fana dan alam baka, berdirilah Pasar Spiritual—" +
            "tempat persinggahan hangat bagi para roh leluhur dan pengelana Nusantara.\n\n" +
            "Namun seiring waktu, manusia mulai melupakan tradisi sesaji dan doa. " +
            "Kabut kelupaan turun menyelimuti Lembah Suci hingga kios-kios sunyi dan padam.\n\n" +
            "Kini hanya tersisa satu Lentera Terakhir bersama Kitsune dan para Kodama. " +
            "Sebagai penjaga pasar baru, nyalakan kembali kehangatan Lembah Suci!",
            15, oboroCream, 70, 164, 660, TextAnchor.UpperCenter);
        loreText.horizontalOverflow = HorizontalWrapMode.Wrap;
        loreText.verticalOverflow = VerticalWrapMode.Overflow;
        loreText.rectTransform.sizeDelta = new Vector2(660f, 190f);

        var nextBtn = UIKit.ClickArea(loreStepGo.transform, "btn-next-lore", 280, 52, 260, 368);
        UIKit.Rect(nextBtn.transform, "bg", 280, 52, 0, 0, oboroGold, 26f);
        UIKit.Label(nextBtn.transform, "Lanjut", 16, oboroBg, 0, 15, 280, TextAnchor.UpperCenter, true);
        nextBtn.onClick.AddListener(ShowIntroStep);

        var backFromLore = UIKit.ClickArea(loreStepGo.transform, "btn-back-lore", 220, 36, 290, 438);
        UIKit.Label(backFromLore.transform, "Kembali ke menu", 14, UIKit.Faint, 0, 8, 220, TextAnchor.UpperCenter);
        backFromLore.onClick.AddListener(GameFlow.ToMenu);

        // Step 2: Instruksi Gameplay (Energi Awal: 40 -> Target Pertama: 100)
        introStepGo = new GameObject("step-intro", typeof(RectTransform));
        introStepGo.transform.SetParent(modal, false);
        UIKit.Stretch((RectTransform)introStepGo.transform);

        UIKit.Label(introStepGo.transform, "Energi Awal: 40   →   Target Pertama: 100", 18, oboroGold, 50, 184, 700, TextAnchor.UpperCenter, true);
        UIKit.Label(introStepGo.transform, "Bangun stan sesaji, batik, dan dupa. Hias pasar agar roh Nusantara datang.", 15, oboroCream, 50, 232, 700, TextAnchor.UpperCenter);
        UIKit.Label(introStepGo.transform, "Klik kiri pasang · T putar · Klik kanan jual · Klik roh untuk dialog", 13, UIKit.Dim, 50, 276, 700, TextAnchor.UpperCenter);

        var start = UIKit.ClickArea(introStepGo.transform, "btn-start", 280, 52, 260, 350);
        UIKit.Rect(start.transform, "bg", 280, 52, 0, 0, oboroGold, 26f);
        UIKit.Label(start.transform, "Mulai Bermain", 16, oboroBg, 0, 15, 280, TextAnchor.UpperCenter, true);
        start.onClick.AddListener(StartSession);

        var back = UIKit.ClickArea(introStepGo.transform, "btn-back", 220, 36, 290, 424);
        UIKit.Label(back.transform, "Kembali ke menu", 14, UIKit.Faint, 0, 8, 220, TextAnchor.UpperCenter);
        back.onClick.AddListener(GameFlow.ToMenu);

        introStepGo.SetActive(false);
    }

    void ShowIntroStep()
    {
        if (loreStepGo != null) loreStepGo.SetActive(false);
        if (introStepGo != null) introStepGo.SetActive(true);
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
