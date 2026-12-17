using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum TutorialStep
{
    Step1_Camera,
    Step2_Clear,
    Step3_BuildAndSell,
    Step4_Npc,
    Step5_PathNight,
    Step6_TradeFog,
    Step7_Complete
}

/// <summary>
/// Single run-state owner for Tutorial.unity (Opsi B: 7 guided steps + isolated TutorialOverrideProfile).
/// </summary>
public class TutorialController : MonoBehaviour
{
    public static TutorialController Instance { get; private set; }
    public const string TutorialCompletedKey = "pasar.tutorial_completed";

    public TutorialStep CurrentStep { get; private set; } = TutorialStep.Step1_Camera;
    public int Step6SubPhase { get; private set; } // 0 = 6A Fog Popover, 1 = 6B Trade Preview, 2 = 6C Real Expand

    [SerializeField] public GameObject rohLeluhurPrefab;

    float panSeconds;
    bool zoomedOrRotated;

    bool standPlaced;
    bool rotatedStand;
    bool upgradeCardInspected;
    bool extraPropSold;

    bool spiritClicked;
    bool visitorServed;

    bool pathPlaced;
    bool lampPlaced;
    bool marketToggledInStep5;
    bool nightReached;

    TutorialOverrideProfile profile;
    TutorialBannerUI banner;
    Building extraCart;
    Building standSesaji;
    Transform tutorialRohLeluhur;
    TutorialDialoguePoolRoot dialoguePool;

    [Serializable]
    class TutorialDialoguePoolRoot
    {
        public float defaultBubbleDuration = 4f;
        public TutorialDialogueEntry[] entries;
    }

    [Serializable]
    class TutorialDialogueEntry
    {
        public string id;
        public float bubbleDurationSeconds = 4f;
        public TutorialDialogueLine[] lines;
    }

    [Serializable]
    class TutorialDialogueLine
    {
        public string speaker;
        public string text;
        public float delayOffsetSeconds;
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        SaveManager.PendingLoad = false;
        profile = GetComponent<TutorialOverrideProfile>() ?? TutorialOverrideProfile.EnsureActive();
        profile.EnableSandbox(allowTradePreview: false, disableRandomEvents: true);
        banner = GetComponent<TutorialBannerUI>() ?? TutorialBannerUI.Instance;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Unsubscribe();
        if (profile != null) profile.ResetAll();
    }

    void Start()
    {
        if (GameSession.Instance != null && !GameSession.Instance.Started)
            GameSession.Instance.Begin();

        var cartGo = GameObject.Find("TutorialExtra_Cart");
        if (cartGo != null) extraCart = cartGo.GetComponent<Building>();

        Subscribe();
        EnterStep(TutorialStep.Step1_Camera);
    }

    void Subscribe()
    {
        GameplayEvents.OnResourcesChanged += OnResourcesChanged;
        GameplayEvents.OnBuildingPlaced += OnBuildingPlaced;
        GameplayEvents.OnSpiritInteracted += OnSpiritInteracted;
        GameplayEvents.OnVisitorServed += OnVisitorServed;
        GameplayEvents.OnMarketOpened += OnMarketToggled;
        GameplayEvents.OnMarketClosed += OnMarketToggled;
        GameplayEvents.OnVillageTraded += OnVillageTraded;
        GameplayEvents.OnAreaExpanded += OnAreaExpanded;
        if (TimeOfDayController.Instance != null) TimeOfDayController.Instance.OnPhaseChanged += OnTimeChanged;
        if (banner != null)
        {
            banner.OnSkipClicked += SkipTutorial;
            banner.OnPrimaryActionClicked += OnPrimaryActionClicked;
        }
    }

    void Unsubscribe()
    {
        GameplayEvents.OnResourcesChanged -= OnResourcesChanged;
        GameplayEvents.OnBuildingPlaced -= OnBuildingPlaced;
        GameplayEvents.OnSpiritInteracted -= OnSpiritInteracted;
        GameplayEvents.OnVisitorServed -= OnVisitorServed;
        GameplayEvents.OnMarketOpened -= OnMarketToggled;
        GameplayEvents.OnMarketClosed -= OnMarketToggled;
        GameplayEvents.OnVillageTraded -= OnVillageTraded;
        GameplayEvents.OnAreaExpanded -= OnAreaExpanded;
        if (TimeOfDayController.Instance != null) TimeOfDayController.Instance.OnPhaseChanged -= OnTimeChanged;
        if (banner != null)
        {
            banner.OnSkipClicked -= SkipTutorial;
            banner.OnPrimaryActionClicked -= OnPrimaryActionClicked;
        }
    }

    void Update()
    {
        if (CurrentStep == TutorialStep.Step1_Camera)
        {
            bool pan = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
            bool zoomRot = Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f || Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.E);
            HandleCameraInput(pan ? Time.unscaledDeltaTime : 0f, zoomRot);
        }
        else if (CurrentStep == TutorialStep.Step3_BuildAndSell)
        {
            if (!rotatedStand && Input.GetKeyDown(KeyCode.T) && BuildingPlacer.Instance != null && BuildingPlacer.Instance.SelectedIndex >= 0)
            {
                rotatedStand = true;
                RefreshBanner();
            }
            if (standPlaced && !upgradeCardInspected && StallUpgradeCardUI.Instance != null && StallUpgradeCardUI.Instance.IsVisible)
            {
                upgradeCardInspected = true;
                RefreshBanner();
            }
            if (standPlaced && !extraPropSold && extraCart == null)
                OnExtraPropSold();
        }
    }

    public void HandleCameraInput(float panDeltaSeconds, bool didZoomOrRotate)
    {
        if (CurrentStep != TutorialStep.Step1_Camera) return;
        panSeconds += Mathf.Max(0f, panDeltaSeconds);
        if (didZoomOrRotate) zoomedOrRotated = true;
        if (panSeconds >= 1.5f && zoomedOrRotated)
            EnterStep(TutorialStep.Step2_Clear);
    }

    public void OnResourcesChanged(int energy, int wood, int stone)
    {
        if (CurrentStep == TutorialStep.Step2_Clear && wood >= 3 && stone >= 3)
            EnterStep(TutorialStep.Step3_BuildAndSell);
    }

    public void OnBuildingPlaced(string id, string kind, bool isProd, string item)
    {
        if (CurrentStep == TutorialStep.Step3_BuildAndSell && id == "Stand Sesaji")
        {
            standPlaced = true;
            foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
                if (b != null && b.buildingId == "Stand Sesaji") { standSesaji = b; break; }
            profile?.SetSellProtection(standSesaji, extraCart);
            RefreshBanner();
            if (extraCart != null && banner != null) banner.ShowWorldBeacon(extraCart.transform);
            if (extraPropSold) EnterStep(TutorialStep.Step4_Npc);
        }
        else if (CurrentStep == TutorialStep.Step5_PathNight)
        {
            if (id == "Path Batu") pathPlaced = true;
            if (id == "Lampu Jalan") lampPlaced = true;
            CheckStep5Complete();
        }
    }

    public void OnExtraPropSold()
    {
        if (CurrentStep != TutorialStep.Step3_BuildAndSell) return;
        extraPropSold = true;
        if (standPlaced) EnterStep(TutorialStep.Step4_Npc);
        else RefreshBanner();
    }

    public void OnSpiritInteracted(string spiritKind)
    {
        if (CurrentStep != TutorialStep.Step4_Npc) return;
        spiritClicked = true;
        if (visitorServed) EnterStep(TutorialStep.Step5_PathNight);
        else RefreshBanner();
    }

    public void OnVisitorServed(string itemName, ItemType itemType, int reward, int totalServed)
    {
        if (CurrentStep != TutorialStep.Step4_Npc) return;
        visitorServed = true;
        ShowPostPurchaseDialogue();
        if (spiritClicked) EnterStep(TutorialStep.Step5_PathNight);
        else RefreshBanner();
    }

    public void OnMarketToggled()
    {
        if (CurrentStep != TutorialStep.Step5_PathNight) return;
        marketToggledInStep5 = true;
        CheckStep5Complete();
    }

    void OnTimeChanged()
    {
        if (CurrentStep == TutorialStep.Step5_PathNight && TimeOfDayController.Instance != null &&
            TimeOfDayController.Instance.CurrentPhase == DayPhase.Malam)
        {
            nightReached = true;
            CheckStep5Complete();
        }
    }

    void CheckStep5Complete()
    {
        if (CurrentStep == TutorialStep.Step5_PathNight && pathPlaced && lampPlaced && marketToggledInStep5 && nightReached)
            EnterStep(TutorialStep.Step6_TradeFog);
        else
            RefreshBanner();
    }

    public void AdvanceStep6ATo6B()
    {
        if (CurrentStep != TutorialStep.Step6_TradeFog || Step6SubPhase != 0) return;
        Step6SubPhase = 1;
        profile?.EnableSandbox(allowTradePreview: true, disableRandomEvents: true);
        RefreshBanner();
    }

    public void OnVillageTraded(string village, string resource, int amount, int energyDelta)
    {
        if (CurrentStep != TutorialStep.Step6_TradeFog || Step6SubPhase > 1) return;
        Step6SubPhase = 2;
        RefreshBanner();
    }

    public void OnAreaExpanded(int newWidth, int newHeight)
    {
        if (CurrentStep == TutorialStep.Step6_TradeFog && newWidth >= 12)
            EnterStep(TutorialStep.Step7_Complete);
    }

    void OnPrimaryActionClicked()
    {
        if (CurrentStep == TutorialStep.Step6_TradeFog && Step6SubPhase == 0)
            AdvanceStep6ATo6B();
        else if (CurrentStep == TutorialStep.Step7_Complete)
            CompleteAndEnterCampaign();
    }

    public void EnterStep(TutorialStep step)
    {
        CurrentStep = step;
        if (profile == null) profile = GetComponent<TutorialOverrideProfile>() ?? TutorialOverrideProfile.EnsureActive();
        profile.EnableSandbox(profile.AllowTradePreview, true);

        switch (step)
        {
            case TutorialStep.Step1_Camera:
                profile.SetAllowedBuildings("__none__");
                profile.SetPathGuard(false, 1);
                break;
            case TutorialStep.Step2_Clear:
                profile.SetAllowedBuildings("__none__");
                break;
            case TutorialStep.Step3_BuildAndSell:
                profile.SetAllowedBuildings("Stand Sesaji");
                profile.SetSellProtection(standSesaji, extraCart);
                break;
            case TutorialStep.Step4_Npc:
                profile.ClearSellProtection();
                profile.SetAllowedBuildings("Stand Sesaji");
                TriggerKitsuneNpcGreeting();
                break;
            case TutorialStep.Step5_PathNight:
                profile.SetAllowedBuildings("Path Batu", "Lampu Jalan");
                profile.SetPathGuard(true, 1);
                break;
            case TutorialStep.Step6_TradeFog:
                Step6SubPhase = 0;
                profile.SetPathGuard(false, 99);
                profile.SetAllowedBuildings();
                break;
            case TutorialStep.Step7_Complete:
                banner?.ShowCodexSummaryModal(CompleteAndEnterCampaign);
                break;
        }
        RefreshBanner();
    }

    void EnsureDialoguePoolLoaded()
    {
        if (dialoguePool != null) return;
        var asset = Resources.Load<TextAsset>("Data/tutorial_dialogue_pool");
        if (asset != null && !string.IsNullOrEmpty(asset.text))
            dialoguePool = JsonUtility.FromJson<TutorialDialoguePoolRoot>(asset.text);
        if (dialoguePool == null)
            dialoguePool = new TutorialDialoguePoolRoot();
    }

    TutorialDialogueEntry FindDialogueEntry(string id)
    {
        EnsureDialoguePoolLoaded();
        if (dialoguePool.entries == null) return null;
        foreach (var e in dialoguePool.entries)
            if (e != null && e.id == id) return e;
        return null;
    }

    void TriggerKitsuneNpcGreeting()
    {
        var kitsune = GameObject.Find("NPC_Kitsune");
        if (kitsune != null && Application.isPlaying && tutorialRohLeluhur == null)
        {
            GameObject prefab = rohLeluhurPrefab;
            if (prefab == null)
            {
                var spawner = FindFirstObjectByType<VisitorSpawner>();
                if (spawner != null && spawner.visitorPrefabs != null)
                {
                    foreach (var p in spawner.visitorPrefabs)
                        if (p != null && p.name.Contains("Roh_Leluhur")) { prefab = p; break; }
                    if (prefab == null && spawner.visitorPrefabs.Length > 0) prefab = spawner.visitorPrefabs[0];
                }
            }
            if (prefab != null)
            {
                Vector3 pos = kitsune.transform.position + new Vector3(1.6f, 0f, 0.4f);
                pos.y = GroundSampler.SampleY(pos.x, pos.z, pos.y);
                var rohGo = Instantiate(prefab, pos, Quaternion.identity);
                rohGo.name = "Tutorial_Roh_Leluhur";
                var v = rohGo.GetComponent<Visitor>();
                if (v != null) v.desiredItem = "Sesaji Bunga";
                tutorialRohLeluhur = rohGo.transform;
            }
        }

        var entry = FindDialogueEntry("tut_kitsune_roh_greeting");
        if (kitsune == null || SpiritSpeechBubbleUI.Instance == null) return;

        float dur = entry != null && entry.bubbleDurationSeconds > 0f ? entry.bubbleDurationSeconds : 4f;
        if (entry != null && entry.lines != null && entry.lines.Length > 0)
        {
            foreach (var line in entry.lines)
            {
                Transform target = line.speaker == "secondary" && tutorialRohLeluhur != null ? tutorialRohLeluhur : kitsune.transform;
                if (line.delayOffsetSeconds <= 0.01f)
                    SpiritSpeechBubbleUI.Instance.Show(target, line.text, dur, BubblePriority.QuestOrEvent);
                else if (Application.isPlaying)
                    StartCoroutine(ShowDelayedBubble(target, line.text, dur, line.delayOffsetSeconds));
            }
        }
        else
        {
            SpiritSpeechBubbleUI.Instance.Show(kitsune.transform, "Selamat datang di Lembah Suci, Roh Leluhur.", dur, BubblePriority.QuestOrEvent);
        }
    }

    IEnumerator ShowDelayedBubble(Transform target, string text, float dur, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (target != null && SpiritSpeechBubbleUI.Instance != null)
            SpiritSpeechBubbleUI.Instance.Show(target, text, dur, BubblePriority.QuestOrEvent);
    }

    void ShowPostPurchaseDialogue()
    {
        if (SpiritSpeechBubbleUI.Instance == null) return;
        Transform target = tutorialRohLeluhur != null ? tutorialRohLeluhur : GameObject.Find("NPC_Kitsune")?.transform;
        if (target == null) return;
        var entry = FindDialogueEntry("tut_roh_post_purchase");
        if (entry != null && entry.lines != null && entry.lines.Length > 0)
        {
            float dur = entry.bubbleDurationSeconds > 0f ? entry.bubbleDurationSeconds : 3.5f;
            SpiritSpeechBubbleUI.Instance.Show(target, entry.lines[0].text, dur, BubblePriority.QuestOrEvent);
        }
    }

    void RefreshBanner()
    {
        if (banner == null) return;
        switch (CurrentStep)
        {
            case TutorialStep.Step1_Camera:
                banner.ShowStep(1, "Langkah 1/7 · Mengenal Lembah Suci",
                    "Geser kamera dengan WASD (>=1.5s) dan Zoom (Scroll) atau Putar (Q/E).");
                break;
            case TutorialStep.Step2_Clear:
                banner.ShowStep(2, "Langkah 2/7 · Bersihkan Lahan",
                    "Klik 'Bersihkan', lalu bersihkan 1 Pohon Pinus (+3 Kayu) dan 1 Batu (+3 Batu).");
                break;
            case TutorialStep.Step3_BuildAndSell:
                string hint3 = !standPlaced
                    ? (rotatedStand
                        ? "Stand Sesaji sudah diputar! Klik kiri lahan untuk memasangnya (15 E)."
                        : "Buka 'Bangun', pilih Stand Sesaji (15 E), tekan (T) untuk putar, lalu pasang.")
                    : (!upgradeCardInspected
                        ? "Klik kiri Stand Sesaji untuk cek kartu Upgrade, lalu klik kanan gerobak ekstra untuk Jual (40%)."
                        : "Klik kanan pada gerobak ekstra di lapangan untuk mempraktikkan Jual (refund 40%).");
                banner.ShowStep(3, "Langkah 3/7 · Bangun & Jual Properti", hint3);
                break;
            case TutorialStep.Step4_Npc:
                banner.ShowStep(4, "Langkah 4/7 · Komunikasi & Layanan Roh",
                    "Pastikan Pasar Terbuka, klik Roh yang datang (+2 E), lalu tunggu 1 transaksi selesai.");
                break;
            case TutorialStep.Step5_PathNight:
                banner.ShowStep(5, "Langkah 5/7 · Jalur, Lentera & Malam",
                    "Pasang 1 Path Batu (+35% speed), 1 Lampu Jalan, toggle Pasar Tutup/Terbuka, lalu ubah Dial Waktu ke Malam.");
                break;
            case TutorialStep.Step6_TradeFog:
                if (Step6SubPhase == 0)
                    banner.ShowStep(6, "Langkah 6A/7 · Syarat Membuka Fog Wall",
                        "Periksa 6 syarat tombol 'Perluas' (Energi, Kayu, Batu, Level, Appeal, Quest).", true, "Buka Pratinjau Dagang");
                else if (Step6SubPhase == 1)
                    banner.ShowStep(6, "Langkah 6B/7 · Pratinjau Dagang Desa (Lv 4)",
                        "Buka 'Dagang' dan beli 1 paket Kayu/Batu dari Desa Alasjati atau Watuagung.");
                else
                    banner.ShowStep(6, "Langkah 6C/7 · Singkirkan Fog Wall!",
                        "Material siap! Klik 'Perluas' untuk memperluas lahan 10×10 → 12×12.");
                break;
            case TutorialStep.Step7_Complete:
                banner.ShowStep(7, "Langkah 7/7 · Siap Menjaga Pasar Nusantara",
                    "Baca ringkasan Codex & Event Acak sebelum masuk ke kampanye utama.", false);
                break;
        }
    }

    public void SkipTutorial()
    {
        CleanupBeforeExit();
        PlayerPrefs.SetInt(TutorialCompletedKey, 1);
        PlayerPrefs.Save();
        if (SceneManager.sceneCountInBuildSettings > 1 && Application.isPlaying)
            SceneManager.LoadScene(GameFlow.GameScene);
    }

    public void CompleteAndEnterCampaign()
    {
        CleanupBeforeExit();
        PlayerPrefs.SetInt(TutorialCompletedKey, 1);
        PlayerPrefs.Save();
        if (Application.isPlaying)
            SceneManager.LoadScene(GameFlow.GameScene);
    }

    void CleanupBeforeExit()
    {
        Time.timeScale = 1f;
        if (BuildingPlacer.Instance != null)
        {
            if (BuildingPlacer.Instance.Cleaning) BuildingPlacer.Instance.ToggleCleaning();
            BuildingPlacer.Instance.Cancel();
        }
        SaveManager.PendingLoad = false;
        if (profile != null) profile.ResetAll();
    }
}
