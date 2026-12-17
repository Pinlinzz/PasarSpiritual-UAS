using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the 6-step interactive Tutorial in Tutorial.unity (8x8 grid, isolated from main save).
/// </summary>
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }
    public static bool IsTutorialActive => Instance != null;

    public int CurrentStep { get; private set; } = 0; // 0..5 (6 steps), 6 = completed
    public const int TotalSteps = 6;

    static readonly string[] StepTitles =
    {
        "Langkah 1/6 · Bangun Stand Pertama",
        "Langkah 2/6 · Bersihkan & Panen Bahan",
        "Langkah 3/6 · Layani Roh Pengunjung",
        "Langkah 4/6 · Sapa Roh di Pasar",
        "Langkah 5/6 · Cek Waktu & Kecepatan",
        "Langkah 6/6 · Buka Buku Misi [J]"
    };

    static readonly string[] StepInstructions =
    {
        "Klik tombol 'Bangun' di bawah, pilih tab Stalls, lalu pasang Stand Sesaji di lahan 8×8.",
        "Klik 'Bersihkan' lalu klik batu/bambu liar untuk memanen Kayu & Batu.",
        "Pastikan Pasar Terbuka, tunggu roh datang dan membeli dari Stand Sesaji.",
        "Klik kiri pada roh yang berjalan di pasar untuk menyapanya (+2 Energi).",
        "Coba klik tombol '1X' untuk mempercepat waktu, atau klik panel Waktu di kiri bawah.",
        "Tekan tombol 'J' (atau klik 'Buku [J]') untuk melihat misi & kisah Pasar Spiritual."
    };

    RectTransform cardRt;
    Text titleLbl, bodyLbl;
    Button nextOrFinishBtn;
    Text nextBtnLbl;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        SaveManager.PendingLoad = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Unsubscribe();
    }

    void Start()
    {
        if (GameSession.Instance != null && !GameSession.Instance.Started)
            GameSession.Instance.Begin();
        Subscribe();
        BuildUI();
        RefreshUI();
    }

    void Subscribe()
    {
        GameplayEvents.OnBuildingPlaced += OnBuildingPlaced;
        GameplayEvents.OnResourcesChanged += OnResourcesChanged;
        GameplayEvents.OnVisitorServed += OnVisitorServed;
        GameplayEvents.OnSpiritInteracted += OnSpiritInteracted;
        if (MarketState.Instance != null) MarketState.Instance.OnStateChanged += OnMarketChanged;
        if (TimeOfDayController.Instance != null) TimeOfDayController.Instance.OnPhaseChanged += OnTimeChanged;
    }

    void Unsubscribe()
    {
        GameplayEvents.OnBuildingPlaced -= OnBuildingPlaced;
        GameplayEvents.OnResourcesChanged -= OnResourcesChanged;
        GameplayEvents.OnVisitorServed -= OnVisitorServed;
        GameplayEvents.OnSpiritInteracted -= OnSpiritInteracted;
        if (MarketState.Instance != null) MarketState.Instance.OnStateChanged -= OnMarketChanged;
        if (TimeOfDayController.Instance != null) TimeOfDayController.Instance.OnPhaseChanged -= OnTimeChanged;
    }

    void OnBuildingPlaced(string id, string kind, bool isProd, string item) { if (CurrentStep == 0) AdvanceStep(); }
    void OnResourcesChanged(int e, int w, int s) { if (CurrentStep == 1 && (w > 20 || s > 15)) AdvanceStep(); }
    void OnVisitorServed(string item, ItemType t, int reward, int served) { if (CurrentStep == 2) AdvanceStep(); }
    void OnSpiritInteracted(string kind) { if (CurrentStep == 3) AdvanceStep(); }
    void OnMarketChanged() { if (CurrentStep == 4) AdvanceStep(); }
    void OnTimeChanged() { if (CurrentStep == 4) AdvanceStep(); }

    void Update()
    {
        if (CurrentStep == 5 && PasarBookUI.IsOpen)
            AdvanceStep();
    }

    public void AdvanceStep()
    {
        if (CurrentStep >= TotalSteps) return;
        CurrentStep++;
        RefreshUI();
        if (cardRt != null) TweenJuice.PlayUiPop(cardRt, 0.2f);
    }

    void BuildUI()
    {
        var hudGo = GameObject.Find("HUD Canvas");
        var canvas = hudGo != null ? hudGo.GetComponent<Canvas>() : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        cardRt = UIKit.Anchored((RectTransform)canvas.transform, "tutorial-card",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -142f), new Vector2(360f, 152f));
        UIKit.Plate(cardRt, "plate", 360, 152, 0, 0, 0.88f).transform.SetAsFirstSibling();

        titleLbl = UIKit.Label(cardRt, "", 14, UIKit.Accent, 16, 12, 328, TextAnchor.UpperLeft, true);
        bodyLbl = UIKit.Label(cardRt, "", 12, UIKit.Text, 16, 38, 328, TextAnchor.UpperLeft);
        bodyLbl.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyLbl.rectTransform.sizeDelta = new Vector2(328f, 64f);

        var skipBtn = UIKit.ClickArea(cardRt, "btn-skip-tutorial", 140, 30, 16, 108);
        UIKit.Rect(skipBtn.transform, "bg", 140, 30, 0, 0, UIKit.Raised, 8f);
        UIKit.Label(skipBtn.transform, "Lewati Tutorial", 11, UIKit.Muted, 0, 7, 140, TextAnchor.UpperCenter, true);
        skipBtn.onClick.AddListener(GameFlow.Play);

        nextOrFinishBtn = UIKit.ClickArea(cardRt, "btn-next-tutorial", 172, 30, 172, 108);
        UIKit.Rect(nextOrFinishBtn.transform, "bg", 172, 30, 0, 0, UIKit.Accent, 8f);
        nextBtnLbl = UIKit.Label(nextOrFinishBtn.transform, "Lanjut Langkah", 11, UIKit.Ground, 0, 7, 172, TextAnchor.UpperCenter, true);
        nextOrFinishBtn.onClick.AddListener(() =>
        {
            if (CurrentStep >= TotalSteps) GameFlow.Play();
            else AdvanceStep();
        });
    }

    void RefreshUI()
    {
        if (titleLbl == null || bodyLbl == null) return;
        if (CurrentStep >= TotalSteps)
        {
            titleLbl.text = "Tutorial Selesai!";
            bodyLbl.text = "Kamu sudah menguasai dasar Pasar Spiritual. Klik tombol di bawah untuk mulai bermain di Lembah Suci!";
            if (nextBtnLbl != null) nextBtnLbl.text = "Masuk Pasar Utama";
            return;
        }
        titleLbl.text = StepTitles[CurrentStep];
        bodyLbl.text = StepInstructions[CurrentStep];
        if (nextBtnLbl != null) nextBtnLbl.text = "Lanjut Langkah";
    }
}
