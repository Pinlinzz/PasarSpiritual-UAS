using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// HUD layar 01 + katalog modal 02 + banner mode bersihkan 03 (aksi hapus menyusul)
public class HudUI : MonoBehaviour
{
    public BuildingPlacer placer;

    // harga perluas lahan (+2 petak per sisi)
    const int ExpandCost = 40;

    RectTransform canvasRt;
    CanvasGroup group;
    Text energyValue, mktLbl;
    Image energyFill, battery, spark;
    Button generator;
    int springIndex = -1;
    Text reputationText;
    Text energyTarget, sessionText, woodText, stoneText, powerLabel, powerRate, generatorLabel, expandLbl, tradeBtnLbl;
    Text todLbl, todLockLbl, todBuffLbl;
    Image todLockBg, todFill;
    CanvasGroup kontrolPanel, catalog, cleanBanner, pausePanel, eventBannerGroup, expandPopover;
    Text eventBannerTitle, eventBannerMsg;
    Text[] expandCondLbls;
    bool expandHovered;
    float expandPopoverUntil;
    bool paused;
    readonly List<Text> rowPrice = new List<Text>();
    readonly List<Text> rowName = new List<Text>();
    readonly List<Text> rowLock = new List<Text>();
    readonly List<Image> rowLines = new List<Image>();
    string activeTab = "All";
    int selected = -1;
    bool shown, cleaning;
    public static bool Paused { get; private set; }
    public static bool CatalogOpen { get; private set; }

    public static bool MatchesCatalogFilter(string label, string kind, string activeTab, string search)
    {
        if (!string.IsNullOrEmpty(activeTab) && activeTab != "Semua")
        {
            if (activeTab == "Esensial" && kind != "Essential") return false;
            if (activeTab == "Dekorasi" && kind != "Dekoratif") return false;
            if (activeTab == "Jalan & Lampu" && !label.Contains("Jalan") && !label.Contains("Lampu") && !label.Contains("Lampion")) return false;
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            if (string.IsNullOrEmpty(label) || !label.ToLowerInvariant().Contains(search.Trim().ToLowerInvariant()))
                return false;
        }
        return true;
    }

    void Awake()
    {
        Paused = false;
        CatalogOpen = false;
        Time.timeScale = 1f;   // jaga-jaga kalau sesi sebelumnya keluar saat jeda
        UIKit.EnsureEventSystem();
        if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
            Camera.main.gameObject.AddComponent<AudioListener>();
        if (MarketState.Instance == null)
            new GameObject("MarketState").AddComponent<MarketState>();
        if (FindFirstObjectByType<BuildingEffects>() == null)
            gameObject.AddComponent<BuildingEffects>();
        if (FindFirstObjectByType<MarketEventManager>() == null)
            gameObject.AddComponent<MarketEventManager>();
        var stallCard = FindFirstObjectByType<StallUpgradeCardUI>() ?? gameObject.AddComponent<StallUpgradeCardUI>();
        if (FindFirstObjectByType<TimeOfDayController>() == null)
            new GameObject("TimeOfDayController").AddComponent<TimeOfDayController>();
        if (FindFirstObjectByType<SpiritSpeechBubbleUI>() == null)
            gameObject.AddComponent<SpiritSpeechBubbleUI>();
        var camp = FindFirstObjectByType<TheLastLanternCampaign>();
        if (camp == null) camp = gameObject.AddComponent<TheLastLanternCampaign>();
        camp.EnsureInitialized();
        if (FindFirstObjectByType<MemoryFragmentManager>() == null)
            gameObject.AddComponent<MemoryFragmentManager>();
        if (FindFirstObjectByType<StoryDialogueUI>() == null)
            gameObject.AddComponent<StoryDialogueUI>();

        BuildCanvas();
        slots = new SaveSlotsUI(canvasRt, SaveCurrentStateToSlot);
        BuildIdentity();
        BuildEnergy();

        BuildTopRight();
        BuildKontrol();
        BuildActionBar();
        BuildCatalog();
        BuildCleanBanner();
        BuildEventBanner();
        BuildPause();
        if (FindFirstObjectByType<QuestTrackerUI>() == null)
            gameObject.AddComponent<QuestTrackerUI>();
        var bookUi = GetComponent<PasarBookUI>() ?? gameObject.AddComponent<PasarBookUI>();
        bookUi.Mount(canvasRt);
        var tradeUi = GetComponent<VillageTradeUI>() ?? gameObject.AddComponent<VillageTradeUI>();
        tradeUi.Mount(canvasRt);
        stallCard.Mount(canvasRt);
        SetVisible(false);
    }

    void OnDestroy()
    {
        Paused = false;
        CatalogOpen = false;
    }

    void Start()
    {
        if (!SaveManager.PendingLoad) return;
        SaveManager.PendingLoad = false;
        if (!SaveManager.TryLoad(SaveManager.ActivePath, out var data)) return;

        var gm = GridManager.Instance;
        if (gm != null)
        {
            while (gm.gridWidth < data.gridWidth && !gm.FullyExpanded) gm.Expand(2, silent: true);
        }
        if (placer != null)
        {
            foreach (var sb in data.buildings)
            {
                var stall = placer.SpawnSaved(sb) as ProductionBuilding;
                if (stall != null) stall.RestoreProduction(sb.stock, sb.productionTimer);
            }
        }
        // Warehouses must exist before LoadState clamps wood and stone to capacity.
        var cm = CurrencyManager.Instance;
        if (cm != null)
        {
            cm.LoadState(data.energy, data.reputation, data.milestone, data.served, data.marketLevel, data.marketXp, data.wood, data.stone);
            cm.RestorePower(data.hasPowerGrid ? data.reserve : CurrencyManager.Capacity, data.generators);
            cm.winEnergy = data.energyTarget > cm.Coins ? data.energyTarget : Mathf.Max(cm.TargetEnergy(), cm.Coins + 1);
        }
        if (MarketState.Instance != null && data.marketClosed)
        {
            MarketState.Instance.SetMarketOpen(false);
            mktLbl.text = "Pasar Tutup";
            mktLbl.color = UIKit.Muted;
        }
        if (MarketState.Instance != null) MarketState.Instance.RecalculateTotalAppeal(silent: true);
        if (QuestManager.Instance != null && data.questState != null)
            QuestManager.Instance.ImportState(data.questState);
        if (StoryManager.Instance != null && data.storyState != null)
            StoryManager.Instance.ImportState(data.storyState);
        if (MemoryFragmentManager.Instance != null && data.discoveredMemoryIds != null)
            MemoryFragmentManager.Instance.ImportDiscoveredIds(data.discoveredMemoryIds);
        if (TimeOfDayController.Instance != null)
        {
            TimeOfDayController.Instance.SetNormalizedTime(data.timeOfDayNormalized);
            TimeOfDayController.Instance.SetLocked(data.timeOfDayLocked);
            TimeOfDayController.Instance.RefreshLanternCache();
        }
        if (QuestTrackerUI.Instance != null) QuestTrackerUI.Instance.Refresh();
        if (GameSession.Instance != null && !GameSession.Instance.Started) GameSession.Instance.Begin();
    }

    void BuildCanvas()
    {
        var go = new GameObject("HUD Canvas");
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvas.pixelPerfect = true;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1560, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        canvasRt = (RectTransform)go.transform;
        group = go.AddComponent<CanvasGroup>();
    }

    void SetVisible(bool on)
    {
        shown = on;
        group.alpha = on ? 1f : 0f;
        group.blocksRaycasts = on;
        // HUD disembunyikan (end screen / belum mulai) → jeda jangan sampai nyangkut
        if (!on && paused)
        {
            paused = false;
            Paused = false;
            pausePanel.alpha = 0f;
            pausePanel.blocksRaycasts = false;
            Time.timeScale = 1f;
        }
    }

    RectTransform ledger, clock, powerTip;
    CanvasGroup dock;
    bool inspectingPower;

    static void Watch(RectTransform area, System.Action<bool> show)
    {
        var trigger = area.gameObject.AddComponent<EventTrigger>();
        foreach (var type in new[]{EventTriggerType.PointerEnter, EventTriggerType.PointerExit})
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => show(type == EventTriggerType.PointerEnter));
            trigger.triggers.Add(entry);
        }
    }

    void BuildIdentity()
    {
        var top = new Vector2(.5f,1);
        ledger = UIKit.Anchored(canvasRt,"Ledger",top,top,new Vector2(0,-18),new Vector2(1512,74));
        UIKit.Plate(ledger,"Brass",1512,74,0,0);
        foreach (int x in new[]{220,406,552,698,848,1230})
            UIKit.Rect(ledger,"Rule",2,40,x,17,UIKit.Accent,0,.26f);
        UIKit.Label(ledger,"Pasar Spiritual",25,UIKit.Accent,20,6,198,TextAnchor.UpperLeft,true);
        sessionText = UIKit.Label(ledger,"",14,UIKit.Muted,20,42,198);
        UIKit.Icon(ledger,UIKit.Symbol.Wood,36,416,19);
        woodText = UIKit.Label(ledger,"",16,UIKit.Text,456,26,94);
        UIKit.Icon(ledger,UIKit.Symbol.Stone,36,562,19);
        stoneText = UIKit.Label(ledger,"",16,UIKit.Text,602,26,94);
    }

    void BuildEnergy()
    {
        var box = UIKit.Node(ledger,"Coins",184,74,222,0);
        UIKit.Icon(box,UIKit.Symbol.Coin,42,9,16);
        energyValue = UIKit.Label(box,"",20,UIKit.Accent,56,13,120,TextAnchor.UpperLeft,true);
        energyTarget = UIKit.Label(box,"",13,UIKit.Muted,56,39,120);
        UIKit.Rect(box,"track",110,3,56,59,UIKit.Raised);
        energyFill = UIKit.Rect(box,"value",88,3,56,59,UIKit.Accent);
        UIKit.Icon(ledger,UIKit.Symbol.Reputation,36,708,19);
        reputationText = UIKit.Label(ledger,"",16,UIKit.Text,748,26,100);
        clock = UIKit.Node(ledger,"Time",280,74,1232,0);

        var mktBtn = UIKit.ClickArea(clock, "btn-market-toggle", 160, 30, 10, 38);
        var mktBg = UIKit.Rect(mktBtn.transform, "bg", 160, 30, 0, 0, UIKit.Raised, 5f);
        mktLbl = UIKit.Label(mktBtn.transform, "Pasar Terbuka", 15, UIKit.Accent, 0, 6, 160, TextAnchor.UpperCenter, true);
        mktBtn.onClick.AddListener(() =>
        {
            if (MarketState.Instance == null) return;
            MarketState.Instance.ToggleMarket();
            bool open = MarketState.Instance.IsOpen;
            mktLbl.text = open ? "Pasar Terbuka" : "Pasar Tutup";
            mktLbl.color = open ? UIKit.Accent : UIKit.Muted;
        });

        var spdBtn = UIKit.ClickArea(clock, "btn-speed-toggle", 70, 30, 190, 38);
        UIKit.Rect(spdBtn.transform, "bg", 70, 30, 0, 0, UIKit.Raised, 5f);
        var spdLbl = UIKit.Label(spdBtn.transform, "1X", 15, UIKit.Text, 0, 6, 70, TextAnchor.UpperCenter, true);
        spdBtn.onClick.AddListener(() =>
        {
            if (MarketState.Instance == null) return;
            MarketState.Instance.ToggleSpeed();
            spdLbl.text = MarketState.Instance.SpeedMultiplier > 1.5f ? "2X" : "1X";
            spdLbl.color = MarketState.Instance.SpeedMultiplier > 1.5f ? UIKit.Accent : UIKit.Text;
        });
        var grid = UIKit.Node(ledger,"Power",378,74,850,0);
        UIKit.Rect(grid,"Hover",378,74,0,0,Color.clear,0,0).raycastTarget = true;
        powerTip = UIKit.Node(grid,"Forecast",360,38,-20,136);
        UIKit.Plate(powerTip,"Frame",360,38,0,0);
        powerRate = UIKit.Label(powerTip,"",16,UIKit.Text,0,8,360,TextAnchor.UpperCenter);
        Watch(grid, on => inspectingPower = on);

        var spirit = UIKit.Node(grid, "SpiritFlame", 44, 44, 6, 14).gameObject.AddComponent<RawImage>();
        spirit.texture = Resources.Load<Texture2D>("SpiritFlame");
        spirit.raycastTarget = false;
        powerLabel = UIKit.Label(grid, "", 17, UIKit.Text, 50, 12, 200, TextAnchor.UpperCenter, true);
        UIKit.Rect(grid, "Track", 190, 8, 55, 44, UIKit.Raised);
        battery = UIKit.Rect(grid, "Reserve", 190, 8, 55, 44, UIKit.Accent);
        spark = UIKit.Rect(battery.transform, "Flow", 20, 8, 0, 0, Color.white, 4);
        if (placer != null)
            springIndex = System.Array.FindIndex(placer.catalog, d => d?.label == CurrencyManager.SpringId);
        generator = UIKit.ClickArea(grid,"generator",110,48,258,13);
        UIKit.Rect(generator.transform,"bg",110,48,0,0,UIKit.Raised,5);
        generatorLabel = UIKit.Label(generator.transform,CurrencyManager.SpringId,16,UIKit.Accent,0,3,110,TextAnchor.UpperCenter,true);
        generator.gameObject.SetActive(springIndex >= 0);
        if (springIndex >= 0)
            UIKit.Label(generator.transform,$"{placer.catalog[springIndex].cost} Koin · +{CurrencyManager.SpringPower} daya",13,UIKit.Muted,0,24,110,TextAnchor.UpperCenter);

        generator.onClick.AddListener(() =>
        {
            ToggleCleanOff();
            if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
            Pick(springIndex);
        });
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == GameFlow.TutorialScene)
            grid.gameObject.SetActive(false);
    }

    SaveSlotsUI slots;

    bool SaveCurrentStateToSlot(int slot)
    {
        var cm = CurrencyManager.Instance;
        var gm = GridManager.Instance;
        var tod = TimeOfDayController.Instance;
        var data = new PasarSaveData
        {
            version = SaveManager.CurrentSchemaVersion,
            gridWidth = gm != null ? gm.gridWidth : 10,
            gridHeight = gm != null ? gm.gridHeight : 10,
            energy = cm != null ? cm.Coins : 40,
            hasPowerGrid = true,
            reserve = cm.Energy,
            generators = cm.Generators,
            energyTarget = cm != null ? cm.winEnergy : 100,
            marketClosed = MarketState.Instance != null && !MarketState.Instance.IsOpen,
            wood = cm != null ? cm.Wood : 20,
            stone = cm != null ? cm.Stone : 15,
            reputation = cm != null ? cm.Reputation : 100,
            milestone = cm != null ? cm.milestone : 1,
            served = cm != null ? cm.Served : 0,
            marketLevel = cm != null ? cm.MarketLevel : 1,
            marketXp = cm != null ? cm.MarketXp : 0,
            storyState = StoryManager.Instance != null ? StoryManager.Instance.ExportState() : new StorySaveSnapshot(),
            questState = QuestManager.Instance != null ? QuestManager.Instance.ExportState() : new QuestSaveSnapshot(),
            discoveredMemoryIds = MemoryFragmentManager.Instance != null ? MemoryFragmentManager.Instance.ExportDiscoveredIds() : new System.Collections.Generic.List<string>(),
            timeOfDayNormalized = tod != null ? tod.NormalizedTime : 0.50f,
            timeOfDayLocked = tod != null && tod.IsLocked
        };
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            var cell = gm != null ? gm.ClosestCell(b.transform.position) : Vector2Int.zero;
            var pb = b.GetComponent<ProductionBuilding>();
            data.buildings.Add(new SavedBuilding
            {
                buildingId = b.buildingId,
                cellX = cell.x,
                cellY = cell.y,
                posX = b.transform.position.x,
                posZ = b.transform.position.z,
                hasWorldPos = true,
                yaw = b.transform.eulerAngles.y,
                level = pb != null ? pb.level : 1,
                stock = pb != null ? pb.Stock : 0,
                productionTimer = pb != null ? pb.ProductionTimer : 0,
                hp = b.hp
            });
        }
        return SaveManager.SaveToSlot(data, slot);
    }

    void BuildTopRight()
    {
        var shortcuts = UIKit.Anchored(ledger,"Shortcuts",Vector2.one,Vector2.one,
            new Vector2(0,-86),new Vector2(540,42));
        UIKit.Plate(shortcuts,"Frame",540,42,0,0);
        foreach (int x in new[]{78,218,326,432})
            UIKit.Rect(shortcuts,"Rule",2,22,x,10,UIKit.Accent,0,.3f);
        var pause = UIKit.ClickArea(shortcuts,"btn-pause",78,38,0,2);
        UIKit.Label(pause.transform,"Jeda",16,UIKit.Accent,0,8,78,TextAnchor.UpperCenter,true);
        pause.onClick.AddListener(TogglePause);
        var tradeBtn = UIKit.ClickArea(shortcuts,"btn-dagang",138,38,80,2);
        tradeBtnLbl = UIKit.Label(tradeBtn.transform, "Dagang (Lv4)", 14, UIKit.Muted, 0, 9, 138, TextAnchor.UpperCenter, true);
        tradeBtn.onClick.AddListener(() =>
        {
            if (VillageTradeUI.Instance != null) VillageTradeUI.Instance.Toggle();
        });

        var bookBtn = UIKit.ClickArea(shortcuts,"btn-buku",104,38,328,2);
        UIKit.Icon(bookBtn.transform,UIKit.Symbol.Journal,26,6,6);
        UIKit.Label(bookBtn.transform,"Buku [J]",15,UIKit.Accent,30,9,70,TextAnchor.UpperCenter,true);
        bookBtn.onClick.AddListener(() =>
        {
            if (PasarBookUI.Instance != null) PasarBookUI.Instance.Toggle(PasarBookTab.Quest);
        });

        // Tombol Codex (Photo Mode dihapus karena di luar scope inti GDD §1.3)
        var codexBtn = UIKit.ClickArea(shortcuts,"btn-codex",106,38,220,2);
        UIKit.Label(codexBtn.transform,"Panduan",16,UIKit.Accent,0,8,106,TextAnchor.UpperCenter,true);
        codexBtn.onClick.AddListener(() => CodexUI.Toggle(canvasRt));

        // Dial Waktu Pagi -> Siang -> Senja -> Malam + Lock + progress bar 0..1 + buff label di kiri-bawah
        var todBox = clock;

        var todBtn = UIKit.ClickArea(todBox, "btn-tod", 172, 34, 4, 2);
        UIKit.Icon(todBtn.transform, UIKit.Symbol.Lantern, 30, 5, 0);
        todLbl = UIKit.Label(todBtn.transform, "Waktu: Senja", 15, UIKit.Accent, 38, 8, 130, TextAnchor.UpperLeft, true);
        todBtn.onClick.AddListener(() =>
        {
            if (TimeOfDayController.Instance == null)
                new GameObject("TimeOfDayController").AddComponent<TimeOfDayController>();
            TimeOfDayController.Instance.NextPhase();
        });

        var lockBtn = UIKit.ClickArea(todBox, "btn-tod-lock", 72, 26, 180, 5);
        todLockBg = UIKit.Rect(lockBtn.transform, "bg", 72, 26, 0, 0, UIKit.Raised, 6f);
        todLockLbl = UIKit.Label(lockBtn.transform, "Kunci", 11, UIKit.Text, 0, 5, 72, TextAnchor.UpperCenter, true);
        lockBtn.onClick.AddListener(() =>
        {
            if (TimeOfDayController.Instance == null)
                new GameObject("TimeOfDayController").AddComponent<TimeOfDayController>();
            TimeOfDayController.Instance.ToggleLock();
        });

        UIKit.Rect(todBox, "tod-track", 244, 3, 8, 33, UIKit.Raised, 2f);
        todFill = UIKit.Rect(todBox, "tod-fill", 122, 3, 8, 33, UIKit.Accent, 2f);
        var tip = UIKit.Node(clock,"Buff",300,38,-24,136);
        UIKit.Plate(tip,"Frame",300,38,0,0);
        todBuffLbl = UIKit.Label(tip,"",15,UIKit.Text,0,9,300,TextAnchor.UpperCenter);
        tip.gameObject.SetActive(false);
        Watch((RectTransform)todBtn.transform, tip.gameObject.SetActive);

        var opt = UIKit.ClickArea(shortcuts,"btn-opsi",106,38,434,2);
        UIKit.Label(opt.transform,"Kontrol",16,UIKit.Text,0,8,106,TextAnchor.UpperCenter);
        opt.onClick.AddListener(() =>
        {
            if (kontrolPanel == null) return;
            bool on = kontrolPanel.alpha < 0.5f;
            kontrolPanel.alpha = on ? 1f : 0f;
        });
    }

    void BuildKontrol()
    {
        var panel = UIKit.Anchored(canvasRt, "kontrol-panel", new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-36f, -142f), new Vector2(300f, 428f));
        kontrolPanel = panel.gameObject.AddComponent<CanvasGroup>();
        kontrolPanel.alpha = 0f;
        var kplate = UIKit.Plate(panel, "plate", 324, 452, -12, -10, 0.62f);
        kplate.transform.SetAsFirstSibling();
        UIKit.Label(panel, "Kontrol", 17, UIKit.Muted, 0, 2, 300);
        string[,] keys =
        {
            { "W A S D", "Geser kamera" },
            { "Scroll", "Zoom" },
            { "Seret tengah", "Putar kamera" },
            { "Q · E", "Putar" },
            { "R · F", "Miringkan" },
            { "Klik kiri", "Pasang" },
            { "Klik aset", "Pindah" },
            { "T", "Putar 90°" },
            { "Klik kanan", "Jual 40%" },
            { "J · L", "Buku Misi / Kisah" },
            { "Home", "Reset kamera" },
            { "Esc", "Jeda" }
        };
        for (int i = 0; i < keys.GetLength(0); i++)
        {
            float y = 34 + i * 32;
            UIKit.Label(panel, keys[i, 0], 15, UIKit.Text, 0, y, 110);
            UIKit.Label(panel, keys[i, 1], 15, UIKit.Faint, 120, y, 180);
            UIKit.Rect(panel, "rule", 300, 1, 0, y + 26, UIKit.Rule);
        }
    }

    void BuildActionBar()
    {
        // Tengah-bawah sesuai Figma "01 HUD in-game"
        var bar = UIKit.Anchored(canvasRt, "aksi", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 32f), new Vector2(570f, 44f));
        dock = bar.gameObject.AddComponent<CanvasGroup>();
        var plate = UIKit.Plate(bar, "plate", 590, 64, -10, -10, 0.6f);
        plate.transform.SetAsFirstSibling();

        var build = UIKit.ClickArea(bar, "btn-bangun", 170, 44, 0, 0);
        UIKit.Rect(build.transform, "bg", 170, 44, 0, 0, UIKit.Accent, 10f);
        UIKit.Icon(build.transform, UIKit.Symbol.Build, 34, 17, 5);
        UIKit.Label(build.transform, "Bangun", 19, UIKit.Ground, 32, 9, 138, TextAnchor.UpperCenter, true);
        build.onClick.AddListener(() => SetCatalog(true));

        var clean = UIKit.ClickArea(bar, "btn-bersihkan", 190, 44, 190, 0);
        UIKit.Rect(clean.transform, "bg", 190, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Icon(clean.transform, UIKit.Symbol.Clean, 34, 14, 5);
        UIKit.Label(clean.transform, "Bersihkan", 19, UIKit.Text, 34, 9, 156, TextAnchor.UpperCenter);
        clean.onClick.AddListener(ToggleClean);

        var expand = UIKit.ClickArea(bar, "btn-perluas", 170, 44, 400, 0);
        UIKit.Rect(expand.transform, "bg", 170, 44, 0, 0, UIKit.Raised, 5f);
        expandLbl = UIKit.Label(expand.transform, "Perluas " + ExpandCost, 13, UIKit.Text, 0, 14, 170, TextAnchor.UpperCenter);
        expand.onClick.AddListener(ExpandLand);

        BuildExpandPopover(bar, expand.gameObject);
    }

    void BuildExpandPopover(RectTransform bar, GameObject expandBtnGo)
    {
        var popRt = UIKit.Anchored(bar, "perluas-popover", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(335f, -184f), new Vector2(300f, 176f));
        UIKit.Plate(popRt, "plate", 300, 176, 0, 0, 0.94f);
        UIKit.Label(popRt, "Syarat Perluas Lahan (6)", 13, UIKit.Accent, 12, 10, 276, TextAnchor.UpperLeft, true);
        expandCondLbls = new Text[6];
        for (int i = 0; i < 6; i++)
            expandCondLbls[i] = UIKit.Label(popRt, "", 12, UIKit.Text, 12, 34 + i * 22, 276, TextAnchor.UpperLeft);

        expandPopover = popRt.gameObject.AddComponent<CanvasGroup>();
        expandPopover.alpha = 0f;
        expandPopover.blocksRaycasts = false;
        expandPopover.interactable = false;

        var trigger = expandBtnGo.AddComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => { expandHovered = true; RefreshExpandPopover(); });
        trigger.triggers.Add(enter);
        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => { expandHovered = false; });
        trigger.triggers.Add(exit);
    }

    void RefreshExpandPopover()
    {
        if (expandCondLbls == null || expandCondLbls.Length < 6) return;
        var gm = GridManager.Instance;
        var cm = CurrencyManager.Instance;
        if (gm == null || cm == null || !cm.TryGetNextExpansionRequirement(out var req)) return;

        var tut = TutorialOverrideProfile.Active;
        bool isTut = tut != null && tut.IsTutorialScene;
        int needE = isTut ? tut.GetTutorialExpandEnergyCost() : req.energy;
        int needW = isTut ? tut.GetTutorialExpandWoodCost() : req.wood;
        int needS = isTut ? tut.GetTutorialExpandStoneCost() : req.stone;
        int minAppeal = isTut ? tut.GetTutorialExpandMinAppeal() : req.minAppeal;
        int minLv = isTut ? 1 : req.minLevel;
        int appeal = MarketState.Instance != null ? MarketState.Instance.TotalAppeal : 0;
        bool questOk = isTut || QuestManager.Instance == null || !QuestManager.Instance.IsCatalogItemLockedByQuest("Perluas", out _);

        SetCondLine(0, cm.Coins >= needE, $"Koin: {cm.Coins} / {needE}");
        SetCondLine(1, cm.Wood >= needW, $"Kayu: {cm.Wood} / {needW}");
        SetCondLine(2, cm.Stone >= needS, $"Batu: {cm.Stone} / {needS}");
        SetCondLine(3, cm.MarketLevel >= minLv, $"Level Pasar: Lv {cm.MarketLevel} / Lv {minLv}");
        SetCondLine(4, appeal >= minAppeal, $"Appeal: {appeal} / {minAppeal}");
        SetCondLine(5, questOk, questOk ? "Quest Lembah: Terpenuhi" : "Quest Lembah: Belum selesai");
    }

    void SetCondLine(int idx, bool ok, string text)
    {
        if (expandCondLbls[idx] == null) return;
        expandCondLbls[idx].text = (ok ? "[✓] " : "[✗] ") + text;
        expandCondLbls[idx].color = ok ? new Color(0.427f, 0.749f, 0.482f, 1f) : new Color(0.878f, 0.322f, 0.322f, 1f);
    }

    // +2 petak tiap sisi lahan (5 tier ekspansi); bangunan lama tidak bergeser
    void ExpandLand()
    {
        var gm = GridManager.Instance;
        var cm = CurrencyManager.Instance;
        if (gm == null || gm.FullyExpanded || cm == null) return;
        if (!cm.TryGetNextExpansionRequirement(out var req)) return;

        var tut = TutorialOverrideProfile.Active;
        int needE = (tut != null && tut.IsTutorialScene) ? tut.GetTutorialExpandEnergyCost() : req.energy;
        int needW = (tut != null && tut.IsTutorialScene) ? tut.GetTutorialExpandWoodCost() : req.wood;
        int needS = (tut != null && tut.IsTutorialScene) ? tut.GetTutorialExpandStoneCost() : req.stone;
        int minAppeal = (tut != null && tut.IsTutorialScene) ? tut.GetTutorialExpandMinAppeal() : req.minAppeal;
        int minLv = (tut != null && tut.IsTutorialScene) ? 1 : req.minLevel;

        int appeal = MarketState.Instance != null ? MarketState.Instance.TotalAppeal : 0;
        if (cm.MarketLevel < minLv)
        {
            expandPopoverUntil = Time.unscaledTime + 5f;
            RefreshExpandPopover();
            FloatingText.Show(gm.GridToWorld(gm.gridWidth / 2, gm.gridHeight / 2) + Vector3.up * 1.5f, $"Butuh Lv {minLv}");
            return;
        }
        if (appeal < minAppeal)
        {
            expandPopoverUntil = Time.unscaledTime + 5f;
            RefreshExpandPopover();
            FloatingText.Show(gm.GridToWorld(gm.gridWidth / 2, gm.gridHeight / 2) + Vector3.up * 1.5f, $"Butuh Appeal {minAppeal}");
            return;
        }
        if (!cm.SpendResources(needE, needW, needS))
        {
            expandPopoverUntil = Time.unscaledTime + 5f;
            RefreshExpandPopover();
            FloatingText.Show(gm.GridToWorld(gm.gridWidth / 2, gm.gridHeight / 2) + Vector3.up * 1.5f, $"Butuh {needE}E {needW}K {needS}B");
            return;
        }
        expandPopoverUntil = 0f;
        gm.Expand();
        cm.RecalculateWarehouseBonus();
    }

    void ToggleClean()
    {
        if (placer != null) placer.ToggleCleaning();
        cleaning = placer != null && placer.Cleaning;
        if (cleanBanner != null)
        {
            cleanBanner.alpha = cleaning ? 1f : 0f;
            cleanBanner.blocksRaycasts = cleaning;
        }
    }

    void BuildCatalog()
    {
        var root = UIKit.Anchored(canvasRt, "katalog", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        UIKit.Stretch(root);
        catalog = root.gameObject.AddComponent<CanvasGroup>();

        var scrim = UIKit.ClickArea(root, "scrim", 0, 0, 0, 0);
        UIKit.Stretch((RectTransform)scrim.transform);
        scrim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
        scrim.onClick.AddListener(() => SetCatalog(false));

        // Pop-up center-bottom ala "05 Niwa-Oboro Build Popup & HUD" dengan 5 Tab
        var panel = UIKit.Anchored(root, "panel", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 122f), new Vector2(840f, 478f));
        panel.localScale = Vector3.one * 1.2f;
        UIKit.Frame(panel, 840, 478);
        UIKit.Label(panel, "Katalog Pasar", 32, UIKit.Accent, 24, 14, 500, TextAnchor.UpperLeft, true);
        var close = UIKit.ClickArea(panel, "catalog-close", 100, 38, 714, 16);
        UIKit.Rect(close.transform, "bg", 100, 38, 0, 0, UIKit.Raised, 8);
        UIKit.Label(close.transform, "Tutup", 16, UIKit.Text, 0, 8, 100, TextAnchor.UpperCenter);
        close.onClick.AddListener(() => SetCatalog(false));
        string[] sections = { "Semua", "Bangunan", "Stan", "Dekorasi", "Alam", "Jalan & Air", "Lampu" };

        string[] tabs = { "All", "Building", "Stalls", "Decor", "Nature", "Paths & Water", "Lights" };
        if (System.Array.IndexOf(tabs, activeTab) < 0) activeTab = tabs[0];
        var tabBgs = new Image[tabs.Length];
        var tabLbls = new Text[tabs.Length];
        var cardGos = new List<GameObject>();
        var cardDefs = new List<BuildingPlacer.Def>();

        var svGo = new GameObject("scroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D));
        svGo.transform.SetParent(panel, false);
        var svRt = (RectTransform)svGo.transform;
        svRt.anchorMin = new Vector2(0f, 1f); svRt.anchorMax = new Vector2(0f, 1f); svRt.pivot = new Vector2(0f, 1f);
        svRt.anchoredPosition = new Vector2(30f, -132f);
        svRt.sizeDelta = new Vector2(800f, 300f);

        var contentGo = new GameObject("content", typeof(RectTransform));
        contentGo.transform.SetParent(svRt, false);
        var contentRt = (RectTransform)contentGo.transform;
        contentRt.anchorMin = new Vector2(0f, 1f); contentRt.anchorMax = new Vector2(0f, 1f); contentRt.pivot = new Vector2(0f, 1f);

        var sr = svGo.GetComponent<ScrollRect>();
        sr.content = contentRt;
        svGo.AddComponent<Image>().color = Color.clear;
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 30f;

        System.Action rebuildLayout = () =>
        {
            sr.StopMovement();
            contentRt.anchoredPosition = Vector2.zero;
            int vis = 0;
            for (int i = 0; i < cardGos.Count; i++)
            {
                bool show = MatchesSection(cardDefs[i], activeTab);
                cardGos[i].SetActive(show);
                if (!show) continue;
                int col = vis % 4;
                int row = vis / 4;
                var rt = (RectTransform)cardGos[i].transform;
                rt.anchoredPosition = new Vector2(col * 198f, -row * 156f);
                vis++;
            }
            int rows = Mathf.CeilToInt(vis / 4f);
            contentRt.sizeDelta = new Vector2(800f, Mathf.Max(300f, rows * 156f));
            for (int t = 0; t < tabs.Length; t++)
            {
                bool on = tabs[t] == activeTab;
                tabBgs[t].color = on ? UIKit.Accent : UIKit.Raised;
                tabLbls[t].color = on ? UIKit.Ground : UIKit.Text;
            }
        };

        for (int t = 0; t < tabs.Length; t++)
        {
            int tIdx = t;
            var tb = UIKit.ClickArea(panel, "tab-" + tabs[t], 104, 36, 30 + t * 112, 74);
            tabBgs[t] = UIKit.Rect(tb.transform, "bg", 104, 36, 0, 0, UIKit.Raised, 8f);
            tabLbls[t] = UIKit.Label(tb.transform, sections[t], 15, UIKit.Text, 0, 8, 104, TextAnchor.UpperCenter, true);
            tb.onClick.AddListener(() => { activeTab = tabs[tIdx]; rebuildLayout(); });
        }

        if (placer != null)
        {
            for (int i = 0; i < placer.catalog.Length; i++)
            {
                int idx = i;
                var d = placer.catalog[i];
                var card = UIKit.ClickArea(contentRt, "card-" + d.label, 186, 144, 0, 0);
                UIKit.Rect(card.transform, "bg", 186, 144, 0, 0, UIKit.Raised, 10f);

                var thumbTex = Resources.Load<Texture2D>(idx == springIndex ? "SpiritFlame" : "Thumbnails/" + d.label.Replace(" ", "_"));
                if (thumbTex != null)
                {
                    var rawGo = new GameObject("thumb", typeof(RectTransform), typeof(RawImage));
                    rawGo.transform.SetParent(card.transform, false);
                    var rRt = (RectTransform)rawGo.transform;
                    rRt.anchorMin = rRt.anchorMax = new Vector2(0f, 1f); rRt.pivot = new Vector2(0f, 1f);
                    rRt.anchoredPosition = new Vector2(67f, -6f);
                    rRt.sizeDelta = new Vector2(52f, 52f);
                    rawGo.GetComponent<RawImage>().texture = thumbTex;
                }
                else
                {
                    UIKit.Rect(card.transform, "thumb-ph", 88, 64, 49, 10, UIKit.Ground, 8f);
                }

                var lockBadge = UIKit.Label(card.transform, d.unlockLevel > 1 ? "Lv " + d.unlockLevel : "", 10, UIKit.Accent, 136, 6, 44, TextAnchor.UpperRight, true);
                var name = UIKit.Label(card.transform, d.label, 15, UIKit.Text, 8, 60, 170, TextAnchor.MiddleCenter);
                name.rectTransform.sizeDelta = new Vector2(170, 42);
                name.verticalOverflow = VerticalWrapMode.Truncate;
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = 10;
                name.resizeTextMaxSize = 15;
                UIKit.Icon(card.transform, UIKit.Symbol.Coin, 20, 52, 100);
                var price = UIKit.Label(card.transform, d.cost + " Koin", 14, UIKit.Accent, 76, 102, 105, TextAnchor.UpperLeft, true);
                UIKit.Label(card.transform, CardInfoTag(d), 11, UIKit.Muted, 8, 122, 170, TextAnchor.UpperCenter);
                var selLine = UIKit.Rect(card.transform, "sel", 140, 2, 23, 140, UIKit.Accent);
                selLine.enabled = false;

                card.onClick.AddListener(() => Pick(idx));
                rowName.Add(name);
                rowPrice.Add(price);
                rowLock.Add(lockBadge);
                rowLines.Add(selLine);
                cardGos.Add(card.gameObject);
                cardDefs.Add(d);
            }
            rebuildLayout();
        }
        UIKit.Label(panel, "Klik kartu untuk pasang · T putar · Esc tutup", 15, UIKit.Faint, 30, 442, 500);
        catalog.alpha = 0f;
        catalog.blocksRaycasts = false;
    }

    public static string CardInfoTag(BuildingPlacer.Def d)
    {
        if (d == null) return "";
        if (d.label == CurrencyManager.SpringId) return "+4 daya · +1 energi/detik";
        string effectTag = BuildingEffects.GetEffectTag(d.label);
        if (!string.IsNullOrEmpty(effectTag)) return effectTag;
        if (d.production && !string.IsNullOrEmpty(d.item)) return "Produksi: " + d.item;
        if (d.gate) return "Gerbang Pengunjung";
        if (BuildingPlacer.IsWalkablePathLabel(d.label)) return "Jalan +35% Kecepatan";
        int appeal = BuildingPlacer.GetAppealBonus(d);
        if (appeal > 0) return "+" + appeal + " Appeal";
        if (string.Equals(d.kind, "Nature", System.StringComparison.OrdinalIgnoreCase)) return "Alam";
        return string.IsNullOrEmpty(d.kind) ? "" : d.kind;
    }

    public static bool MatchesSection(BuildingPlacer.Def d, string tab)
    {
        if (d == null) return false;
        if (tab == "All") return true;
        if (d.label == CurrencyManager.SpringId) return tab == "Building" || tab == "Paths & Water";
        string l = d.label ?? "";
        if (tab == "Nature") return string.Equals(d.kind, "Nature", System.StringComparison.OrdinalIgnoreCase);
        if (string.Equals(d.kind, "Nature", System.StringComparison.OrdinalIgnoreCase)) return false;
        if (tab == "Stalls") return d.production;
        if (tab == "Lights") return l.Contains("Lampu") || l.Contains("Lampion") || l.Contains("Lantern");
        if (tab == "Paths & Water") return l.Contains("Path") || l.Contains("Kolam") || l.Contains("Bridge") || l.Contains("Canal") || l.Contains("Jembatan");
        if (tab == "Building") return d.gate || l.Contains("Menara") || l.Contains("Joglo") || l.Contains("Pendopo Agung") || l.Contains("Lumbung") || l.Contains("Candi") || l.Contains("Gerbang") || l.Contains("Pendopo Leluhur");
        return !d.production && !l.Contains("Lampu") && !l.Contains("Lampion") && !l.Contains("Lantern") &&
               !l.Contains("Path") && !l.Contains("Kolam") && !l.Contains("Bridge") && !l.Contains("Canal") && !l.Contains("Jembatan") &&
               !d.gate && !l.Contains("Menara") && !l.Contains("Joglo") && !l.Contains("Pendopo Agung") &&
               !l.Contains("Gerbang") && !l.Contains("Pendopo Leluhur");
    }

    void Pick(int index)
    {
        if (placer == null || index < 0 || index >= placer.catalog.Length) return;
        var def = placer.catalog[index];
        int mLv = CurrencyManager.Instance != null ? CurrencyManager.Instance.MarketLevel : 1;
        if (mLv < def.unlockLevel) return;
        if (QuestManager.Instance != null && QuestManager.Instance.IsCatalogItemLockedByQuest(def.label, out _)) return;
        placer.Select(index);
        selected = index;
        for (int i = 0; i < rowLines.Count; i++)
        {
            rowLines[i].enabled = i == selected;
            rowLines[i].rectTransform.sizeDelta = new Vector2(Mathf.Max(60f, rowName[i].preferredWidth), 1f);
        }
        SetCatalog(false);
    }

    void SetCatalog(bool on)
    {
        if (catalog == null) return;
        CatalogOpen = on;
        catalog.alpha = on ? 1f : 0f;
        catalog.blocksRaycasts = on;
        if (on)
        {
            catalog.transform.SetAsLastSibling();
            ToggleCleanOff();
            if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
        }
    }

    void ToggleCleanOff()
    {
        if (!cleaning) return;
        ToggleClean();
    }

    // menu jeda: Esc
    void BuildPause()
    {
        var root = UIKit.Anchored(canvasRt, "jeda", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        UIKit.Stretch(root);
        pausePanel = root.gameObject.AddComponent<CanvasGroup>();

        var scrim = UIKit.ClickArea(root, "scrim", 0, 0, 0, 0);
        UIKit.Stretch((RectTransform)scrim.transform);
        scrim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);

        var panel = UIKit.Anchored(root, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 406f));
        // Mini BGM player ala Oboro no Ichi di sebelah kiri tombol Opsi
        var bgmBox = UIKit.Anchored(panel, "bgm-player", new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-40f, 54f), new Vector2(280f, 44f));
        UIKit.Plate(bgmBox, "plate", 280, 44, 0, 0, 0.6f).transform.SetAsFirstSibling();
        var trackLabel = UIKit.Label(bgmBox, AudioManager.Instance != null ? AudioManager.Instance.CurrentTrackName : "Gamelan Senja",
            16, UIKit.Text, 12, 11, 150, TextAnchor.MiddleLeft);
        trackLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
        trackLabel.resizeTextForBestFit = true;
        trackLabel.resizeTextMinSize = 11;
        trackLabel.resizeTextMaxSize = 16;

        var prevBtn = UIKit.ClickArea(bgmBox, "bgm-prev", 30, 30, 168, 7);
        UIKit.Label(prevBtn.transform, "<", 14, UIKit.Muted, 0, 5, 30, TextAnchor.UpperCenter);
        prevBtn.onClick.AddListener(() =>
        {
            if (AudioManager.Instance == null) return;
            AudioManager.Instance.PrevTrack();
            trackLabel.text = AudioManager.Instance.CurrentTrackName;
        });

        var playBtn = UIKit.ClickArea(bgmBox, "bgm-play", 34, 30, 202, 7);
        var playLbl = UIKit.Label(playBtn.transform, "II", 12, UIKit.Accent, 0, 7, 34, TextAnchor.UpperCenter);
        playBtn.onClick.AddListener(() =>
        {
            if (AudioManager.Instance == null) return;
            AudioManager.Instance.TogglePlayPause();
            playLbl.text = AudioManager.Instance.IsPlaying ? "II" : ">";
        });

        var nextBtn = UIKit.ClickArea(bgmBox, "bgm-next", 30, 30, 240, 7);
        UIKit.Label(nextBtn.transform, ">", 14, UIKit.Muted, 0, 5, 30, TextAnchor.UpperCenter);
        nextBtn.onClick.AddListener(() =>
        {
            if (AudioManager.Instance == null) return;
            AudioManager.Instance.NextTrack();
            trackLabel.text = AudioManager.Instance.CurrentTrackName;
        });

        panel.localScale = Vector3.one * 1.35f;
        UIKit.Frame(panel, 360, 406);

        UIKit.Label(panel, "Jeda", 33, UIKit.Accent, 0, 16, 360, TextAnchor.UpperCenter, true);
        UIKit.Label(panel, "Pasar berhenti sejenak.", 15, UIKit.Muted, 0, 62, 360, TextAnchor.UpperCenter);
        UIKit.Rect(panel, "rule", 304, 1, 28, 92, UIKit.Border);

        var resume = UIKit.ClickArea(panel, "btn-lanjut", 304, 44, 28, 112);
        UIKit.Rect(resume.transform, "bg", 304, 44, 0, 0, UIKit.Accent, 10f);
        UIKit.Label(resume.transform, "Lanjut", 19, UIKit.Ground, 0, 9, 304, TextAnchor.UpperCenter, true);
        resume.onClick.AddListener(TogglePause);

        void SlotButton(bool saving, int y)
        {
            var btn = UIKit.ClickArea(panel, saving ? "pause-save" : "pause-load", 304, 44, 28, y);
            UIKit.Rect(btn.transform, "bg", 304, 44, 0, 0, UIKit.Raised, 10);
            var label = UIKit.Label(btn.transform, saving ? "Simpan Permainan" : "Muat Permainan", 19,
                UIKit.Text, 0, 9, 304, TextAnchor.UpperCenter);
            btn.onClick.AddListener(() =>
            {
                if (saving && (TutorialManager.IsTutorialActive || TutorialOverrideProfile.Active?.IsTutorialScene == true))
                {
                    label.text = "Tidak tersedia di latihan";
                    return;
                }
                slots.Open(saving);
            });
        }
        SlotButton(true, 168);
        SlotButton(false, 224);

        var quit = UIKit.ClickArea(panel, "btn-keluar", 304, 44, 28, 336);
        UIKit.Rect(quit.transform, "bg", 304, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(quit.transform, "Keluar ke menu", 19, UIKit.Text, 0, 9, 304, TextAnchor.UpperCenter);
        quit.onClick.AddListener(() => { Time.timeScale = 1f; GameFlow.ToMenu(); });

        var settingsBtn = UIKit.ClickArea(panel, "btn-pengaturan", 304, 44, 28, 280);
        UIKit.Rect(settingsBtn.transform, "bg", 304, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(settingsBtn.transform, "Pengaturan", 19, UIKit.Accent, 0, 9, 304, TextAnchor.UpperCenter);
        SettingsUI.Build(canvasRt);
        settingsBtn.onClick.AddListener(SettingsUI.Open);

        pausePanel.alpha = 0f;
        pausePanel.blocksRaycasts = false;
    }

    void TogglePause()
    {
        if (!shown) return;   // HUD tersembunyi (end screen / belum mulai) → tak boleh jeda
        paused = !paused;
        Paused = paused;
        if (paused) pausePanel.transform.SetAsLastSibling();
        pausePanel.alpha = paused ? 1f : 0f;
        pausePanel.blocksRaycasts = paused;
        float speed = MarketState.Instance != null ? MarketState.Instance.SpeedMultiplier : 1f;
        Time.timeScale = paused ? 0f : speed;
    }

    void BuildCleanBanner()
    {
        var banner = UIKit.Anchored(canvasRt, "clean-banner", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -207f), new Vector2(560f, 64f));
        var bg = banner.gameObject.AddComponent<Image>();
        bg.sprite = UIKit.Rounded;
        bg.type = Image.Type.Sliced;
        bg.color = UIKit.Surface;
        cleanBanner = banner.gameObject.AddComponent<CanvasGroup>();
        UIKit.Label(banner, "Mode bersihkan", 18, UIKit.Text, 24, 18, 220);
        UIKit.Label(banner, "·", 18, UIKit.Dim, 220, 18, 20);
        UIKit.Label(banner, "5 spirit per aset", 16, UIKit.Accent, 248, 20, 240);
        cleanBanner.alpha = 0f;
        cleanBanner.blocksRaycasts = false;
    }

    void BuildEventBanner()
    {
        var banner = UIKit.Anchored(canvasRt, "event-banner", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -206f), new Vector2(520f, 64f));
        UIKit.Plate(banner, "plate", 520, 64, 0, 0, 0.85f).transform.SetAsFirstSibling();
        eventBannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
        eventBannerTitle = UIKit.Label(banner, "", 14, UIKit.Accent, 18, 10, 484, TextAnchor.UpperLeft, true);
        eventBannerMsg = UIKit.Label(banner, "", 12, UIKit.Text, 18, 32, 484);
        eventBannerGroup.alpha = 0f;
        eventBannerGroup.blocksRaycasts = false;
    }

    void Update()
    {
        if (slots.Visible)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) slots.Close();
            return;
        }
        var session = GameSession.Instance;
        bool talking = StoryDialogueUI.Instance != null && StoryDialogueUI.Instance.IsOpen;
        dock.alpha = Mathf.MoveTowards(dock.alpha, talking ? 0 : 1, Time.unscaledDeltaTime * 7);
        dock.blocksRaycasts = dock.interactable = !talking;
        var cmCheck = CurrencyManager.Instance;
        bool over = cmCheck != null && (cmCheck.Won || cmCheck.CampaignWon || cmCheck.Lost);
        bool shouldShow = session != null && session.Started && !over;
        if (shouldShow != shown) SetVisible(shouldShow);
        if (over && catalog != null && catalog.alpha > 0.5f) SetCatalog(false);
        if (over && VillageTradeUI.IsOpen && VillageTradeUI.Instance != null) VillageTradeUI.Instance.SetOpen(false);

        if (shouldShow && !paused && !CatalogOpen && !PasarBookUI.IsOpen && Input.GetKeyDown(KeyCode.V))
        {
            if (VillageTradeUI.Instance != null) VillageTradeUI.Instance.Toggle();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SettingsUI.CloseIfOpen() || CodexUI.CloseIfOpen()) return;
            if (paused) TogglePause();
            else if (VillageTradeUI.IsOpen)
                VillageTradeUI.Instance?.SetOpen(false);
            else if (PasarBookUI.IsOpen || PasarBookUI.EscConsumedFrame == Time.frameCount)
                PasarBookUI.Instance?.SetOpen(false);
            else if (catalog != null && catalog.alpha > 0.5f) SetCatalog(false);
            else if (cleaning) ToggleClean();
            else if (BuildingPlacer.EscConsumedFrame != Time.frameCount && (placer == null || !placer.Busy)) TogglePause();
        }

        var tod = TimeOfDayController.Instance;
        if (tod != null && todLbl != null)
        {
            todLbl.text = "Waktu: " + tod.CurrentPhase;
            if (todFill != null)
                todFill.rectTransform.sizeDelta = new Vector2(Mathf.Max(6f, 244f * tod.NormalizedTime), 3f);
            if (todBuffLbl != null)
                todBuffLbl.text = tod.GetActiveBuffLabel();
            if (todLockBg != null && todLockLbl != null)
            {
                todLockBg.color = tod.IsLocked ? UIKit.Accent : UIKit.Raised;
                todLockLbl.color = tod.IsLocked ? UIKit.Ground : UIKit.Text;
                todLockLbl.text = tod.IsLocked ? "Terkunci" : "Kunci";
            }
        }

        var evm = MarketEventManager.Instance;
        if (eventBannerGroup != null)
        {
            bool showEv = evm != null && evm.BannerTimer > 0f;
            eventBannerGroup.alpha = showEv ? Mathf.Clamp01(evm.BannerTimer) : 0f;
            if (showEv)
            {
                eventBannerTitle.text = evm.LastEventTitle;
                eventBannerMsg.text = evm.LastEventMessage;
            }
        }

        var cm = CurrencyManager.Instance;
        if (cm == null) return;
        energyValue.text = $"{cm.Coins} Koin";
        energyTarget.text = "Target " + cm.winEnergy;
        sessionText.text = $"Lv {cm.MarketLevel} ({cm.MarketXp}/{cm.XpToNextLevel} XP) · Sesi {cm.milestone}";
        woodText.text = $"Kayu {cm.Wood}/{cm.WoodCapacity}";
        stoneText.text = $"Batu {cm.Stone}/{cm.StoneCapacity}";
        bool deficit = cm.NetPower < 0;
        float width = 190 * Mathf.Clamp01(cm.Energy / CurrencyManager.Capacity);
        bool critical = deficit && cm.Energy <= 25;
        float pulse = .5f + .5f * Mathf.Sin(Time.time * (critical ? 7f : 2.5f));
        battery.rectTransform.sizeDelta = new Vector2(width, 8);
        powerLabel.color = deficit ? UIKit.Negative : new Color(.38f, 1f, .86f);
        battery.color = Color.Lerp(powerLabel.color, Color.white, pulse * (critical ? .55f : .15f));
        float phase = Mathf.Repeat(Time.time * (critical ? .85f : .42f), 1f);
        float travel = Mathf.Max(0, width - 20);
        spark.enabled = travel > 0 && cm.NetPower != 0;
        spark.rectTransform.anchoredPosition = new Vector2(travel * (deficit ? 1 - phase : phase), 0);
        spark.color = new Color(1, 1, 1, .75f * Mathf.Sin(phase * Mathf.PI));
        powerLabel.text = $"Energi Spiritual {Mathf.CeilToInt(cm.Energy)}%";
        powerTip.gameObject.SetActive(critical || inspectingPower);
        powerRate.text = deficit && cm.Energy <= 25
            ? $"Padam dalam {Mathf.CeilToInt(cm.Energy / -cm.NetPower)} detik! Bangun Telaga Roh."
            : $"Pasokan {cm.Supply}   ·   Beban {cm.Demand}   ·   {cm.NetPower:+0.##;-0.##;0}/s";
        generator.interactable = springIndex >= 0 && !talking && !paused && cm.Coins >= placer.catalog[springIndex].cost;
        generatorLabel.color = generator.interactable ? UIKit.Accent : UIKit.Dim;
        if (expandLbl != null)
        {
            var tut = TutorialOverrideProfile.Active;
            if (tut != null && tut.IsTutorialScene && !GridManager.Instance.FullyExpanded)
                expandLbl.text = $"Perluas {tut.GetTutorialExpandEnergyCost()} koin ·{tut.GetTutorialExpandWoodCost()}K·{tut.GetTutorialExpandStoneCost()}B";
            else if (cm.TryGetNextExpansionRequirement(out var nextReq))
                expandLbl.text = $"Perluas {nextReq.energy} koin ·{nextReq.wood}K·{nextReq.stone}B";
            else
                expandLbl.text = "Lahan Maks 20×20";
        }
        if (expandPopover != null)
        {
            bool showPop = (expandHovered || Time.unscaledTime < expandPopoverUntil) && GridManager.Instance != null && !GridManager.Instance.FullyExpanded;
            expandPopover.alpha = showPop ? 1f : 0f;
            if (showPop) RefreshExpandPopover();
        }
        if (tradeBtnLbl != null)
        {
            bool preview = TutorialOverrideProfile.Active != null && TutorialOverrideProfile.Active.AllowTradePreview;
            bool unlocked = cm.MarketLevel >= VillageTradeUI.UnlockMarketLevel || preview;
            tradeBtnLbl.text = unlocked ? (preview && cm.MarketLevel < VillageTradeUI.UnlockMarketLevel ? "Dagang (Pratinjau)" : "Dagang [V]") : $"Dagang (Lv{VillageTradeUI.UnlockMarketLevel})";
            tradeBtnLbl.color = unlocked ? UIKit.Accent : UIKit.Muted;
        }
        float ratio = Mathf.Clamp01((float)cm.Coins / cm.winEnergy);
        energyFill.rectTransform.sizeDelta = new Vector2(110f * ratio, 3f);
        reputationText.text = "Reputasi " + cm.Reputation;

        if (placer == null) return;
        int marketLv = cm.MarketLevel;
        for (int i = 0; i < rowPrice.Count && i < placer.catalog.Length; i++)
        {
            var d = placer.catalog[i];
            bool lvLocked = marketLv < d.unlockLevel;
            bool questLocked = QuestManager.Instance != null && QuestManager.Instance.IsCatalogItemLockedByQuest(d.label, out _);
            bool locked = lvLocked || questLocked;
            bool afford = !locked && cm.CanAfford(d.cost);
            rowPrice[i].color = afford ? UIKit.Accent : UIKit.Dim;
            rowName[i].color = locked ? UIKit.Dim : (afford ? UIKit.Text : UIKit.Faint);
            if (i < rowLock.Count && rowLock[i] != null)
            {
                rowLock[i].text = questLocked ? "Misi" : (lvLocked ? "Lv " + d.unlockLevel : "");
                rowLock[i].color = UIKit.Accent;
            }
        }
    }
}
