using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Non-blocking top-center uGUI tutorial banner, world-space beacon ring,
/// and Step 7 compact Codex modal using UIKit true-black flat styling.
/// </summary>
public class TutorialBannerUI : MonoBehaviour
{
    public static TutorialBannerUI Instance { get; private set; }

    RectTransform bannerRt;
    CanvasGroup bannerGroup;
    Text titleLbl, hintLbl;
    Button skipBtn, actionBtn;
    Text actionBtnLbl;

    RectTransform codexModalRt;
    CanvasGroup codexGroup;

    LineRenderer beaconRing;
    Transform beaconTarget;

    public event Action OnSkipClicked;
    public event Action OnPrimaryActionClicked;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void ShowStep(int index, string title, string hint, bool allowSkip = true, string primaryActionLabel = null)
    {
        EnsureUI();
        if (bannerGroup != null)
        {
            bannerGroup.alpha = 1f;
            bannerGroup.blocksRaycasts = true;
        }
        if (titleLbl != null) titleLbl.text = title ?? $"Langkah {index}";
        if (hintLbl != null) hintLbl.text = hint ?? "";
        if (skipBtn != null) skipBtn.gameObject.SetActive(allowSkip);

        if (actionBtn != null)
        {
            bool hasAction = !string.IsNullOrEmpty(primaryActionLabel);
            actionBtn.gameObject.SetActive(hasAction);
            if (hasAction && actionBtnLbl != null) actionBtnLbl.text = primaryActionLabel;
        }

        if (bannerRt != null) TweenJuice.PlayUiPop(bannerRt, 0.18f);
    }

    public void HideBanner()
    {
        if (bannerGroup != null)
        {
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
        }
        ShowWorldBeacon(null);
    }

    public void ShowWorldBeacon(Transform target)
    {
        beaconTarget = target;
        if (target == null)
        {
            if (beaconRing != null) beaconRing.enabled = false;
            return;
        }

        if (beaconRing == null)
        {
            var go = new GameObject("TutorialWorldBeacon");
            go.transform.SetParent(transform, false);
            beaconRing = go.AddComponent<LineRenderer>();
            beaconRing.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            beaconRing.useWorldSpace = true;
            beaconRing.loop = true;
            beaconRing.positionCount = 24;
            beaconRing.startWidth = beaconRing.endWidth = 0.09f;
            beaconRing.startColor = beaconRing.endColor = UIKit.Accent;
        }
        beaconRing.enabled = true;
        UpdateBeaconPositions();
    }

    public void ShowCodexSummaryModal(Action onConfirm)
    {
        EnsureUI();
        if (codexModalRt == null || codexGroup == null)
        {
            onConfirm?.Invoke();
            return;
        }
        codexGroup.alpha = 1f;
        codexGroup.blocksRaycasts = true;
        var confirmBtn = codexModalRt.Find("btn-confirm-campaign")?.GetComponent<Button>();
        if (confirmBtn != null)
        {
            confirmBtn.onClick.RemoveAllListeners();
            confirmBtn.onClick.AddListener(() =>
            {
                codexGroup.alpha = 0f;
                codexGroup.blocksRaycasts = false;
                onConfirm?.Invoke();
            });
        }
    }

    void Update()
    {
        if (beaconRing != null && beaconRing.enabled)
        {
            if (beaconTarget == null || !beaconTarget.gameObject.activeInHierarchy)
            {
                beaconRing.enabled = false;
                beaconTarget = null;
            }
            else UpdateBeaconPositions();
        }
    }

    void UpdateBeaconPositions()
    {
        if (beaconRing == null || beaconTarget == null) return;
        float pulse = 1.15f + Mathf.Sin(Time.unscaledTime * 4f) * 0.15f;
        Vector3 c = beaconTarget.position;
        for (int i = 0; i < 24; i++)
        {
            float a = (i / 24f) * Mathf.PI * 2f;
            beaconRing.SetPosition(i, new Vector3(c.x + Mathf.Cos(a) * pulse, 0.14f, c.z + Mathf.Sin(a) * pulse));
        }
    }

    void EnsureUI()
    {
        if (bannerRt != null) return;
        var hudGo = GameObject.Find("HUD Canvas");
        var canvas = hudGo != null ? hudGo.GetComponent<Canvas>() : FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            var go = new GameObject("Tutorial Canvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;
            canvas.pixelPerfect = true;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(UIKit.ReferenceW, UIKit.ReferenceH);
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
        }

        // Non-blocking top-center banner (under top-center energy/market bar)
        bannerRt = UIKit.Anchored((RectTransform)canvas.transform, "tutorial-banner",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -202f), new Vector2(560f, 118f));
        bannerGroup = bannerRt.gameObject.AddComponent<CanvasGroup>();
        UIKit.Plate(bannerRt, "plate", 560, 118, 0, 0, 0.90f).transform.SetAsFirstSibling();

        titleLbl = UIKit.Label(bannerRt, "", 14, UIKit.Accent, 18, 12, 390, TextAnchor.UpperLeft, true);
        hintLbl = UIKit.Label(bannerRt, "", 12, UIKit.Text, 18, 36, 524, TextAnchor.UpperLeft);
        hintLbl.horizontalOverflow = HorizontalWrapMode.Wrap;
        hintLbl.rectTransform.sizeDelta = new Vector2(524f, 44f);

        skipBtn = UIKit.ClickArea(bannerRt, "btn-skip-tutorial", 124, 26, 420, 82);
        UIKit.Rect(skipBtn.transform, "bg", 124, 26, 0, 0, UIKit.Raised, 6f);
        UIKit.Label(skipBtn.transform, "Lewati Tutorial", 11, UIKit.Muted, 0, 5, 124, TextAnchor.UpperCenter, true);
        skipBtn.onClick.AddListener(() => OnSkipClicked?.Invoke());

        actionBtn = UIKit.ClickArea(bannerRt, "btn-tutorial-action", 190, 26, 18, 82);
        UIKit.Rect(actionBtn.transform, "bg", 190, 26, 0, 0, UIKit.Accent, 6f);
        actionBtnLbl = UIKit.Label(actionBtn.transform, "Lanjut", 11, UIKit.Ground, 0, 5, 190, TextAnchor.UpperCenter, true);
        actionBtn.onClick.AddListener(() => OnPrimaryActionClicked?.Invoke());
        actionBtn.gameObject.SetActive(false);

        // Step 7 compact Codex & Event Mitigation modal (hidden & non-blocking by default)
        codexModalRt = UIKit.Anchored((RectTransform)canvas.transform, "tutorial-codex-modal",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 340f));
        codexGroup = codexModalRt.gameObject.AddComponent<CanvasGroup>();
        codexGroup.alpha = 0f;
        codexGroup.blocksRaycasts = false;
        UIKit.Plate(codexModalRt, "plate", 560, 340, 0, 0, 0.96f).transform.SetAsFirstSibling();
        UIKit.Label(codexModalRt, "Codex · Bekal Lembah Suci", 18, UIKit.Accent, 24, 20, 512, TextAnchor.UpperLeft, true);
        var summary = UIKit.Label(codexModalRt,
            "Di kampanye utama (GameplayDemo), pasar akan menghadapi 6 Event Acak:\n" +
            "• Kebakaran Pasar → Mitigasi dengan Sumur & Kolam Air\n" +
            "• Badai Lembah → Lindungi stan dengan Pendopo & Gazebo\n" +
            "• Penyamun Hutan → Kurangi rampasan dengan Menara Kentongan & Gerbang\n" +
            "• Pajak Roh → Potong biaya dengan Rumah Joglo & Cart\n" +
            "• Festival Lentera & Berkah Panen → Bonus energi & panen 2x!\n\n" +
            "Catatan: Progres tutorial terpisah & tidak menimpa simpanan utama.",
            12, UIKit.Text, 24, 58, 512, TextAnchor.UpperLeft);
        summary.horizontalOverflow = HorizontalWrapMode.Wrap;
        summary.rectTransform.sizeDelta = new Vector2(512f, 200f);

        var confirmBtn = UIKit.ClickArea(codexModalRt, "btn-confirm-campaign", 240, 38, 160, 282);
        UIKit.Rect(confirmBtn.transform, "bg", 240, 38, 0, 0, UIKit.Accent, 8f);
        UIKit.Label(confirmBtn.transform, "Mulai Petualangan Utama", 13, UIKit.Ground, 0, 9, 240, TextAnchor.UpperCenter, true);
    }
}
