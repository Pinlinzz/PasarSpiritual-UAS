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
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        var root = (RectTransform)go.transform;
        group = go.AddComponent<CanvasGroup>();

        UIKit.Panorama(root);
        UIKit.Fullscreen(root, "Dusk", UIKit.Ground, .42f);
        WayangPrologue.Create(root);
        var modal = UIKit.Anchored(root, "intro-modal", new Vector2(.31f,.5f),
            Vector2.one * .5f, Vector2.zero, new Vector2(650, 676));
        UIKit.Frame(modal, 650, 676);
        UIKit.Label(modal, "PASAR NUSANTARA", 17, UIKit.Accent, 48, 53, 554, TextAnchor.UpperCenter, true);
        UIKit.Label(modal, "The Last Lantern", 62, UIKit.Text, 0, 88, 650, TextAnchor.UpperCenter, true);
        // Step 1: Latar Belakang Cerita (ditampilkan lebih dulu sebelum instruksi Koin Awal)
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
            20, UIKit.Muted, 40, 181, 570, TextAnchor.UpperCenter);
        loreText.horizontalOverflow = HorizontalWrapMode.Wrap;
        loreText.verticalOverflow = VerticalWrapMode.Overflow;
        loreText.rectTransform.sizeDelta = new Vector2(570f, 290f);

        var nextBtn = UIKit.ClickArea(loreStepGo.transform, "btn-next-lore", 280, 52, 185, 482);
        UIKit.Rect(nextBtn.transform, "bg", 280, 52, 0, 0, UIKit.Accent, 26f);
        UIKit.Label(nextBtn.transform, "Lanjut", 24, UIKit.Ground, 0, 9, 280, TextAnchor.UpperCenter, true);
        nextBtn.onClick.AddListener(ShowIntroStep);

        var backFromLore = UIKit.ClickArea(loreStepGo.transform, "btn-back-lore", 220, 36, 215, 558);
        UIKit.Label(backFromLore.transform, "Kembali ke menu", 18, UIKit.Faint, 0, 8, 220, TextAnchor.UpperCenter);
        backFromLore.onClick.AddListener(GameFlow.ToMenu);

        // Step 2: Instruksi Gameplay (Koin Awal: 40 -> Target Pertama: 100)
        introStepGo = new GameObject("step-intro", typeof(RectTransform));
        introStepGo.transform.SetParent(modal, false);
        UIKit.Stretch((RectTransform)introStepGo.transform);

        UIKit.Label(introStepGo.transform, "Setiap stan memakai 2 daya. Bangunan lain 1.", 23, UIKit.Muted, 0, 196, 650, TextAnchor.UpperCenter);
        UIKit.Label(introStepGo.transform, "Telaga Roh memasok 4 daya untuk mengisi energi.", 23, UIKit.Muted, 0, 230, 650, TextAnchor.UpperCenter);
        UIKit.Rect(introStepGo.transform, "Rule", 518, 1, 66, 294, UIKit.Rule);
        UIKit.Label(introStepGo.transform, "Koin awal", 20, UIKit.Faint, 72, 321, 215, TextAnchor.UpperCenter);
        UIKit.Label(introStepGo.transform, "Target pertama", 20, UIKit.Faint, 363, 321, 215, TextAnchor.UpperCenter);
        UIKit.Label(introStepGo.transform, "40", 52, UIKit.Text, 72, 348, 215, TextAnchor.UpperCenter, true);
        UIKit.Label(introStepGo.transform, "100", 52, UIKit.Accent, 363, 348, 215, TextAnchor.UpperCenter, true);
        UIKit.Rect(introStepGo.transform, "Divider", 1, 74, 325, 327, UIKit.Rule);
        UIKit.Rect(introStepGo.transform, "Rule", 518, 1, 66, 433, UIKit.Rule);
        var start = UIKit.ClickArea(introStepGo.transform, "btn-start", 380, 70, 135, 482);
        UIKit.Rect(start.transform, "bg", 380, 70, 0, 0, UIKit.Accent, 10);
        UIKit.Label(start.transform, "Buka Pasar", 32, UIKit.Ground, 0, 11, 380, TextAnchor.MiddleCenter, true);
        start.onClick.AddListener(() => LeafCurtain.RevealMarket(StartSession));
        var back = UIKit.ClickArea(introStepGo.transform, "btn-back", 300, 56, 175, 568);
        UIKit.Label(back.transform, "Kembali ke menu", 20, UIKit.Muted, 0, 14, 300, TextAnchor.UpperCenter);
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
        group.gameObject.SetActive(false);
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    void Update()
    {
        if (!hidden && GameSession.Instance != null && GameSession.Instance.Started) StartSession();
    }
}
