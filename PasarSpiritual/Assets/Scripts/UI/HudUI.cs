using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// HUD layar 01 + katalog modal 02 + banner mode bersihkan 03 (aksi hapus menyusul)
public class HudUI : MonoBehaviour
{
    public BuildingPlacer placer;

    // harga perluas lahan (+2 petak per sisi)
    const int ExpandCost = 40;

    RectTransform canvasRt;
    CanvasGroup group;
    Text energyValue;
    Image energyFill;
    Text reputationText;
    Text energyTarget, sessionText;
    CanvasGroup kontrolPanel, catalog, cleanBanner, pausePanel;
    bool paused, photoMode;
    readonly List<Text> rowPrice = new List<Text>();
    readonly List<Text> rowName = new List<Text>();
    readonly List<Image> rowLines = new List<Image>();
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
        Time.timeScale = 1f;   // jaga-jaga kalau sesi sebelumnya keluar saat jeda
        UIKit.EnsureEventSystem();
        if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
            Camera.main.gameObject.AddComponent<AudioListener>();
        if (MarketState.Instance == null)
            new GameObject("MarketState").AddComponent<MarketState>();
        if (FindFirstObjectByType<StallUpgradeCardUI>() == null)
            gameObject.AddComponent<StallUpgradeCardUI>();
        if (FindFirstObjectByType<SpiritSpeechBubbleUI>() == null)
            gameObject.AddComponent<SpiritSpeechBubbleUI>();

        BuildCanvas();
        BuildIdentity();
        BuildEnergy();
        BuildSaveButton();
        BuildTopRight();
        BuildKontrol();
        BuildActionBar();
        BuildCatalog();
        BuildCleanBanner();
        BuildPause();
        SetVisible(false);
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

    void BuildIdentity()
    {
        // Kiri-atas sesuai Figma "01 HUD in-game": Energi + Lv + Reputasi
        UIKit.Plate(canvasRt, "id-plate", 292, 88, 24, 24, 0.72f);
        UIKit.Label(canvasRt, "Pasar Spiritual", 28, UIKit.Accent, 44, 34, 280, TextAnchor.UpperLeft, true);
        sessionText = UIKit.Label(canvasRt, "Lv 1 · Pasar Nusantara", 16, UIKit.Muted, 44, 74, 280);
    }

    void BuildEnergy()
    {
        var box = UIKit.Anchored(canvasRt, "energi", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -30f), new Vector2(300f, 120f));
        var plate = UIKit.Plate(box, "plate", 320, 168, -10, -6, 0.6f);
        plate.transform.SetAsFirstSibling();
        UIKit.Label(box, "Energi spiritual", 17, UIKit.Muted, 0, 2, 300, TextAnchor.UpperCenter);
        energyValue = UIKit.Label(box, "40", 44, UIKit.Accent, 40, 18, 120, TextAnchor.UpperRight, true);
        energyTarget = UIKit.Label(box, "/ 100", 17, UIKit.Faint, 166, 48, 90);
        UIKit.Rect(box, "track", 220, 6, 40, 80, UIKit.Raised);
        energyFill = UIKit.Rect(box, "value", 88, 6, 40, 80, UIKit.Accent);
        reputationText = UIKit.Label(box, "Reputasi 100", 16, UIKit.Faint, 0, 91, 300, TextAnchor.UpperCenter);

        // Toggle Pasar Terbuka / Tutup + 1X/2X Speed ala Oboro no Ichi
        var mktBtn = UIKit.ClickArea(box, "btn-market-toggle", 160, 34, 28, 119);
        var mktBg = UIKit.Rect(mktBtn.transform, "bg", 160, 34, 0, 0, UIKit.Raised, 14f);
        var mktLbl = UIKit.Label(mktBtn.transform, "Pasar Terbuka", 15, UIKit.Accent, 0, 6, 160, TextAnchor.UpperCenter, true);
        mktBtn.onClick.AddListener(() =>
        {
            if (MarketState.Instance == null) return;
            MarketState.Instance.ToggleMarket();
            bool open = MarketState.Instance.IsOpen;
            mktLbl.text = open ? "Pasar Terbuka" : "Pasar Tutup";
            mktLbl.color = open ? UIKit.Accent : UIKit.Muted;
        });

        var spdBtn = UIKit.ClickArea(box, "btn-speed-toggle", 70, 34, 202, 119);
        UIKit.Rect(spdBtn.transform, "bg", 70, 34, 0, 0, UIKit.Raised, 14f);
        var spdLbl = UIKit.Label(spdBtn.transform, "1X", 15, UIKit.Text, 0, 6, 70, TextAnchor.UpperCenter, true);
        spdBtn.onClick.AddListener(() =>
        {
            if (MarketState.Instance == null) return;
            MarketState.Instance.ToggleSpeed();
            spdLbl.text = MarketState.Instance.SpeedMultiplier > 1.5f ? "2X" : "1X";
            spdLbl.color = MarketState.Instance.SpeedMultiplier > 1.5f ? UIKit.Accent : UIKit.Text;
        });
    }

    void BuildSaveButton()
    {
        var saveBtn = UIKit.ClickArea(canvasRt, "btn-simpan", 96, 32, 40, 62);
        var saveRt = (RectTransform)saveBtn.transform;
        saveRt.anchorMin = saveRt.anchorMax = saveRt.pivot = Vector2.zero;
        saveRt.anchoredPosition = new Vector2(24f, 32f);
        UIKit.Plate(saveBtn.transform, "plate", 96, 32, 0, 0, 0.65f).transform.SetAsFirstSibling();
        var saveLbl = UIKit.Label(saveBtn.transform, "Simpan", 15, UIKit.Text, 0, 7, 96, TextAnchor.UpperCenter, true);
        saveBtn.onClick.AddListener(() =>
        {
            var data = new PasarSaveData
            {
                gridWidth = GridManager.Instance != null ? GridManager.Instance.gridWidth : 10,
                gridHeight = GridManager.Instance != null ? GridManager.Instance.gridHeight : 10,
                energy = CurrencyManager.Instance != null ? CurrencyManager.Instance.Energy : 40,
                reputation = CurrencyManager.Instance != null ? CurrencyManager.Instance.Reputation : 100,
                milestone = CurrencyManager.Instance != null ? CurrencyManager.Instance.milestone : 1,
                served = CurrencyManager.Instance != null ? CurrencyManager.Instance.Served : 0
            };
            bool ok = SaveManager.Save(data);
            saveLbl.text = ok ? "Tersimpan!" : "Gagal";
        });
    }

    void BuildTopRight()
    {
        // Mini BGM player ala Oboro no Ichi di sebelah kiri tombol Opsi
        var bgmBox = UIKit.Anchored(canvasRt, "bgm-player", new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-24f, -24f), new Vector2(280f, 44f));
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

        // Tombol Codex & Photo Mode sesuai desain Figma "05 Niwa-Oboro Build Popup & HUD"
        var codexBtn = UIKit.ClickArea(canvasRt, "btn-codex", 94, 38, 0, 0);
        var crt = (RectTransform)codexBtn.transform;
        crt.anchorMin = crt.anchorMax = new Vector2(1f, 1f);
        crt.pivot = new Vector2(1f, 1f);
        crt.anchoredPosition = new Vector2(-230f, -78f);
        UIKit.Plate(codexBtn.transform, "plate", 94, 38, 0, 0, 0.7f).transform.SetAsFirstSibling();
        UIKit.Label(codexBtn.transform, "Panduan", 16, UIKit.Accent, 0, 8, 94, TextAnchor.UpperCenter, true);
        codexBtn.onClick.AddListener(() => CodexUI.Toggle(canvasRt));

        var photoBtn = UIKit.ClickArea(canvasRt, "btn-photo", 94, 38, 0, 0);
        var prt = (RectTransform)photoBtn.transform;
        prt.anchorMin = prt.anchorMax = new Vector2(1f, 1f);
        prt.pivot = new Vector2(1f, 1f);
        prt.anchoredPosition = new Vector2(-127f, -78f);
        UIKit.Plate(photoBtn.transform, "plate", 94, 38, 0, 0, 0.7f).transform.SetAsFirstSibling();
        UIKit.Label(photoBtn.transform, "Foto", 16, UIKit.Text, 0, 8, 94, TextAnchor.UpperCenter, true);
        photoBtn.onClick.AddListener(() => { photoMode = true; SetVisible(false); });

        // Dial Waktu Pagi -> Siang -> Senja -> Malam di kiri-bawah (di atas tombol Simpan)
        var todBox = UIKit.Anchored(canvasRt, "tod-dial", new Vector2(0f, 0f), Vector2.zero, new Vector2(24f, 76f), new Vector2(190f, 36f));
        UIKit.Plate(todBox, "plate", 190, 36, 0, 0, 0.68f).transform.SetAsFirstSibling();
        var todBtn = UIKit.ClickArea(todBox, "btn-tod", 190, 36, 0, 0);
        var todLbl = UIKit.Label(todBtn.transform, "Waktu: Senja", 16, UIKit.Accent, 0, 9, 190, TextAnchor.UpperCenter, true);
        todBtn.onClick.AddListener(() =>
        {
            if (TimeOfDayController.Instance == null)
                new GameObject("TimeOfDayController").AddComponent<TimeOfDayController>();
            TimeOfDayController.Instance.NextPhase();
            todLbl.text = "Waktu: " + TimeOfDayController.Instance.CurrentPhase;
        });

        var opt = UIKit.ClickArea(canvasRt, "btn-opsi", 94, 38, 0, 0);
        var rt = (RectTransform)opt.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-24f, -78f);
        UIKit.Plate(opt.transform, "plate", 94, 38, 0, 0);
        UIKit.Label(opt.transform, "Kontrol", 16, UIKit.Text, 0, 8, 94, TextAnchor.UpperCenter);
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
            new Vector2(-36f, -142f), new Vector2(300f, 376f));
        kontrolPanel = panel.gameObject.AddComponent<CanvasGroup>();
        kontrolPanel.alpha = 0f;
        var kplate = UIKit.Plate(panel, "plate", 324, 404, -12, -10, 0.62f);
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
            { "Home", "Reset kamera" },
            { "Esc", "Jeda / keluar foto" }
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
        var plate = UIKit.Plate(bar, "plate", 590, 64, -10, -10, 0.6f);
        plate.transform.SetAsFirstSibling();

        var build = UIKit.ClickArea(bar, "btn-bangun", 170, 44, 0, 0);
        UIKit.Rect(build.transform, "bg", 170, 44, 0, 0, UIKit.Accent, 10f);
        UIKit.Label(build.transform, "Bangun", 19, UIKit.Ground, 0, 9, 170, TextAnchor.UpperCenter, true);
        build.onClick.AddListener(() => SetCatalog(true));

        var clean = UIKit.ClickArea(bar, "btn-bersihkan", 190, 44, 190, 0);
        UIKit.Rect(clean.transform, "bg", 190, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(clean.transform, "Bersihkan", 19, UIKit.Text, 0, 9, 190, TextAnchor.UpperCenter);
        clean.onClick.AddListener(ToggleClean);

        var expand = UIKit.ClickArea(bar, "btn-perluas", 170, 44, 400, 0);
        UIKit.Rect(expand.transform, "bg", 170, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(expand.transform, "Perluas " + ExpandCost, 19, UIKit.Text, 0, 9, 170, TextAnchor.UpperCenter);
        expand.onClick.AddListener(ExpandLand);
    }

    // +2 petak tiap sisi lahan; bangunan lama tidak bergeser
    void ExpandLand()
    {
        var gm = GridManager.Instance;
        if (gm == null || gm.FullyExpanded) return;
        if (CurrencyManager.Instance == null || !CurrencyManager.Instance.Spend(ExpandCost)) return;
        gm.Expand();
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
        string[] sections = { "Semua", "Bangunan", "Stan", "Dekorasi", "Jalan & Air", "Lampu" };

        string[] tabs = { "All", "Building", "Stalls", "Decor", "Paths & Water", "Lights" };
        string activeTab = tabs[0];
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
            var tb = UIKit.ClickArea(panel, "tab-" + tabs[t], 122, 36, 30 + t * 132, 74);
            tabBgs[t] = UIKit.Rect(tb.transform, "bg", 122, 36, 0, 0, UIKit.Raised, 8f);
            tabLbls[t] = UIKit.Label(tb.transform, sections[t], 15, UIKit.Text, 0, 8, 122, TextAnchor.UpperCenter, true);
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

                var thumbTex = Resources.Load<Texture2D>("Thumbnails/" + d.label.Replace(" ", "_"));
                if (thumbTex != null)
                {
                    var rawGo = new GameObject("thumb", typeof(RectTransform), typeof(RawImage));
                    rawGo.transform.SetParent(card.transform, false);
                    var rRt = (RectTransform)rawGo.transform;
                    rRt.anchorMin = rRt.anchorMax = new Vector2(0f, 1f); rRt.pivot = new Vector2(0f, 1f);
                    rRt.anchoredPosition = new Vector2(61f, -7f);
                    rRt.sizeDelta = new Vector2(64f, 64f);
                    rawGo.GetComponent<RawImage>().texture = thumbTex;
                }
                else
                {
                    UIKit.Rect(card.transform, "thumb-ph", 88, 64, 49, 10, UIKit.Ground, 8f);
                }

                var name = UIKit.Label(card.transform, d.label, 15, UIKit.Text, 8, 72, 170, TextAnchor.MiddleCenter);
                name.rectTransform.sizeDelta = new Vector2(170, 42);
                name.verticalOverflow = VerticalWrapMode.Truncate;
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = 10;
                name.resizeTextMaxSize = 15;
                var price = UIKit.Label(card.transform, d.cost + " Energi", 14, UIKit.Accent, 8, 115, 170, TextAnchor.UpperCenter, true);
                var selLine = UIKit.Rect(card.transform, "sel", 140, 2, 23, 140, UIKit.Accent);
                selLine.enabled = false;

                card.onClick.AddListener(() => Pick(idx));
                rowName.Add(name);
                rowPrice.Add(price);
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

    static bool MatchesSection(BuildingPlacer.Def d, string tab)
    {
        if (d == null) return false;
        if (tab == "All") return true;
        string l = d.label ?? "";
        if (tab == "Stalls") return d.production;
        if (tab == "Lights") return l.Contains("Lampu") || l.Contains("Lampion") || l.Contains("Lantern");
        if (tab == "Paths & Water") return l.Contains("Path") || l.Contains("Kolam") || l.Contains("Bridge") || l.Contains("Canal");
        if (tab == "Building") return d.gate || l.Contains("Menara") || l.Contains("Joglo") || l.Contains("Pendopo Agung") || l.Contains("Lumbung") || l.Contains("Candi");
        return !d.production && !l.Contains("Lampu") && !l.Contains("Lampion") && !l.Contains("Lantern") &&
               !l.Contains("Path") && !l.Contains("Kolam") && !l.Contains("Bridge") && !l.Contains("Canal") &&
               !d.gate && !l.Contains("Menara") && !l.Contains("Joglo") && !l.Contains("Pendopo Agung");
    }

    void Pick(int index)
    {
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

        var panel = UIKit.Anchored(root, "panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 296f));
        panel.localScale = Vector3.one * 1.35f;
        var bg = panel.gameObject.AddComponent<Image>();
        bg.sprite = UIKit.Rounded;
        bg.type = Image.Type.Sliced;
        bg.color = UIKit.Surface;

        UIKit.Label(panel, "Jeda", 30, UIKit.Accent, 28, 26, 300, TextAnchor.UpperLeft, true);
        UIKit.Label(panel, "Pasar berhenti sejenak.", 14, UIKit.Muted, 28, 62, 300);
        UIKit.Rect(panel, "rule", 304, 1, 28, 92, UIKit.Border);

        var resume = UIKit.ClickArea(panel, "btn-lanjut", 304, 44, 28, 112);
        UIKit.Rect(resume.transform, "bg", 304, 44, 0, 0, UIKit.Accent, 10f);
        UIKit.Label(resume.transform, "Lanjut", 19, UIKit.Ground, 0, 9, 304, TextAnchor.UpperCenter, true);
        resume.onClick.AddListener(TogglePause);

        var quit = UIKit.ClickArea(panel, "btn-keluar", 304, 44, 28, 224);
        UIKit.Rect(quit.transform, "bg", 304, 44, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(quit.transform, "Keluar ke menu", 19, UIKit.Text, 0, 9, 304, TextAnchor.UpperCenter);
        quit.onClick.AddListener(() => { Time.timeScale = 1f; GameFlow.ToMenu(); });

        var settingsBtn = UIKit.ClickArea(panel, "btn-pengaturan", 304, 44, 28, 170);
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
        pausePanel.alpha = paused ? 1f : 0f;
        pausePanel.blocksRaycasts = paused;
        Time.timeScale = paused ? 0f : 1f;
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

    void Update()
    {
        var session = GameSession.Instance;
        var cmCheck = CurrencyManager.Instance;
        bool over = cmCheck != null && (cmCheck.Won || cmCheck.Lost);
        bool shouldShow = session != null && session.Started && !over;
        if (photoMode)
        {
            if (shouldShow && !Input.GetKeyDown(KeyCode.Escape)) return;
            photoMode = false;
            SetVisible(shouldShow);
            return;
        }
        if (shouldShow != shown) SetVisible(shouldShow);
        if (over && catalog != null && catalog.alpha > 0.5f) SetCatalog(false);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SettingsUI.CloseIfOpen() || CodexUI.CloseIfOpen()) return;
            if (paused) TogglePause();
            else if (catalog != null && catalog.alpha > 0.5f) SetCatalog(false);
            else if (cleaning) ToggleClean();
            else if (BuildingPlacer.EscConsumedFrame != Time.frameCount && (placer == null || !placer.Busy)) TogglePause();
        }

        var cm = CurrencyManager.Instance;
        if (cm == null) return;
        energyValue.text = cm.Energy.ToString();
        energyTarget.text = "/ " + cm.winEnergy;
        sessionText.text = "Sesi " + cm.milestone + " · Pasar Nusantara";
        float ratio = Mathf.Clamp01((float)cm.Energy / cm.winEnergy);
        energyFill.rectTransform.sizeDelta = new Vector2(220f * ratio, 6f);
        reputationText.text = "Reputasi " + cm.Reputation;

        if (placer == null) return;
        for (int i = 0; i < rowPrice.Count && i < placer.catalog.Length; i++)
        {
            bool afford = cm.CanAfford(placer.catalog[i].cost);
            rowPrice[i].color = afford ? UIKit.Accent : UIKit.Dim;
            rowName[i].color = afford ? UIKit.Text : UIKit.Faint;
        }
    }
}
