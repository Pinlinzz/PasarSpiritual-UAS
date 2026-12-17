using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum PasarBookTab
{
    Quest,
    Story,
    Memory
}

/// <summary>
/// Shared 2-page Book UI for Task 5F (Misi Aktif [J]) and Task 5G (Kisah: The Last Lantern [L]).
/// Matches Figma screens 09 and 10.
/// </summary>
public class PasarBookUI : MonoBehaviour
{
    public static PasarBookUI Instance { get; private set; }
    public static bool IsOpen { get; private set; }
    public static int EscConsumedFrame { get; private set; }

    RectTransform canvasRt;
    GameObject modalRoot;
    PasarBookTab activeTab = PasarBookTab.Quest;

    Image tabQuestBg, tabStoryBg, tabMemBg;
    Text tabQuestLbl, tabStoryLbl, tabMemLbl;

    RectTransform leftListRt;
    readonly List<GameObject> leftItems = new List<GameObject>();

    Text rightEyebrow, rightTitle, rightBody, rightMeta, rightBoxHeader, rightBoxLine1, rightBoxLine2;
    GameObject rightBox1, rightBox2;
    Button primaryActionBtn;
    Image primaryActionBg;
    Text primaryActionLbl;
    Button prevPageBtn, nextPageBtn;

    string selectedQuestId;
    string selectedChapterId;
    string selectedMemoryId;
    int storyPageIndex;

    public void Mount(RectTransform canvas)
    {
        Instance = this;
        IsOpen = false;
        canvasRt = canvas;
        EnsureBuilt();
        SetOpen(false);
    }

    void OnDestroy()
    {
        if (Instance == this) IsOpen = false;
    }

    public void Toggle(PasarBookTab tab)
    {
        if (IsOpen && activeTab == tab)
        {
            SetOpen(false);
            return;
        }
        Open(tab);
    }

    public void Open(PasarBookTab tab)
    {
        activeTab = tab;
        SetOpen(true);
        Refresh();
    }

    public void SetOpen(bool on)
    {
        IsOpen = on;
        if (modalRoot != null) modalRoot.SetActive(on);
        if (on)
        {
            if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
            Refresh();
            var bookFrame = modalRoot != null ? modalRoot.transform.Find("book-frame") as RectTransform : null;
            if (bookFrame != null && Application.isPlaying) TweenJuice.PlayUiPop(bookFrame, 0.18f);
        }
    }

    void Update()
    {
        var session = GameSession.Instance;
        if (session != null && !session.Started) return;
        var cm = CurrencyManager.Instance;
        if (cm != null && (cm.Won || cm.Lost))
        {
            if (IsOpen) SetOpen(false);
            return;
        }
        if (HudUI.Paused || HudUI.CatalogOpen) return;

        if (Input.GetKeyDown(KeyCode.J))
            Toggle(PasarBookTab.Quest);
        else if (Input.GetKeyDown(KeyCode.L))
            Toggle(PasarBookTab.Story);
        else if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            EscConsumedFrame = Time.frameCount;
            SetOpen(false);
        }
    }

    void EnsureBuilt()
    {
        if (modalRoot != null || canvasRt == null) return;

        modalRoot = new GameObject("pasar-book-modal", typeof(RectTransform));
        modalRoot.transform.SetParent(canvasRt, false);
        UIKit.Stretch((RectTransform)modalRoot.transform);

        var scrim = UIKit.Fullscreen(modalRoot.transform, "book-scrim", Color.black, 0.78f);
        scrim.raycastTarget = true;
        scrim.gameObject.AddComponent<Button>().onClick.AddListener(() => SetOpen(false));

        var book = UIKit.Anchored(modalRoot.transform, "book-frame",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1240f, 760f));
        UIKit.Rect(book, "cover-bg", 1240, 760, 0, 0, new Color(0.094f, 0.133f, 0.106f, 0.98f), 20f).raycastTarget = true;

        // Top bookmark tabs
        var tabQ = UIKit.ClickArea(book, "tab-quest", 168, 40, 28, 22);
        tabQuestBg = UIKit.Rect(tabQ.transform, "bg", 168, 40, 0, 0, UIKit.Accent, 10f);
        tabQuestLbl = UIKit.Label(tabQ.transform, "Misi Aktif [J]", 14, UIKit.Ground, 0, 10, 168, TextAnchor.UpperCenter, true);
        tabQ.onClick.AddListener(() => { activeTab = PasarBookTab.Quest; Refresh(); });

        var tabS = UIKit.ClickArea(book, "tab-story", 236, 40, 206, 22);
        tabStoryBg = UIKit.Rect(tabS.transform, "bg", 236, 40, 0, 0, UIKit.Raised, 10f);
        tabStoryLbl = UIKit.Label(tabS.transform, "Kisah: The Last Lantern [L]", 13, UIKit.Text, 0, 11, 236, TextAnchor.UpperCenter, true);
        tabS.onClick.AddListener(() => { activeTab = PasarBookTab.Story; Refresh(); });

        var tabM = UIKit.ClickArea(book, "tab-memory", 164, 40, 454, 22);
        tabMemBg = UIKit.Rect(tabM.transform, "bg", 164, 40, 0, 0, UIKit.Raised, 10f);
        tabMemLbl = UIKit.Label(tabM.transform, "Memori (0/5)", 13, UIKit.Text, 0, 11, 164, TextAnchor.UpperCenter, true);
        tabM.onClick.AddListener(() => { activeTab = PasarBookTab.Memory; Refresh(); });

        var closeBtn = UIKit.ClickArea(book, "btn-close", 124, 38, 1088, 23);
        UIKit.Rect(closeBtn.transform, "bg", 124, 38, 0, 0, UIKit.Raised, 10f);
        UIKit.Label(closeBtn.transform, "Tutup [Esc]", 13, UIKit.Text, 0, 10, 124, TextAnchor.UpperCenter, true);
        closeBtn.onClick.AddListener(() => SetOpen(false));

        // Left & Right pages
        UIKit.Rect(book, "left-page-bg", 582, 658, 28, 78, new Color(0.078f, 0.118f, 0.090f, 1f), 12f);
        UIKit.Rect(book, "spine", 4, 658, 618, 78, new Color(0.85f, 0.72f, 0.45f, 0.35f), 2f);
        UIKit.Rect(book, "right-page-bg", 582, 658, 630, 78, new Color(0.102f, 0.145f, 0.114f, 1f), 12f);

        leftListRt = UIKit.Anchored(book, "left-list",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(56f, -104f), new Vector2(526f, 608f));

        var rightRt = UIKit.Anchored(book, "right-content",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(662f, -104f), new Vector2(518f, 608f));

        rightEyebrow = UIKit.Label(rightRt, "", 12, UIKit.Accent, 0, 0, 518, TextAnchor.UpperLeft, true);
        rightTitle = WrapLabel(UIKit.Label(rightRt, "", 24, UIKit.Text, 0, 26, 518, TextAnchor.UpperLeft, true), 518f, 36f);
        rightBody = WrapLabel(UIKit.Label(rightRt, "", 14, UIKit.Text, 0, 68, 518), 518f, 132f);

        rightBox1 = UIKit.Anchored(rightRt, "box-1", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -210f), new Vector2(518f, 98f)).gameObject;
        UIKit.Rect(rightBox1.transform, "bg", 518, 98, 0, 0, UIKit.Raised, 10f);
        rightBoxHeader = UIKit.Label(rightBox1.transform, "OBJECTIVE", 11, UIKit.Accent, 18, 14, 482, TextAnchor.UpperLeft, true);
        rightBoxLine1 = WrapLabel(UIKit.Label(rightBox1.transform, "", 14, UIKit.Text, 18, 42, 482), 482f, 50f);

        rightBox2 = UIKit.Anchored(rightRt, "box-2", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -324f), new Vector2(518f, 106f)).gameObject;
        UIKit.Rect(rightBox2.transform, "bg", 518, 106, 0, 0, new Color(0.055f, 0.082f, 0.063f, 1f), 10f);
        UIKit.Label(rightBox2.transform, "HADIAH PENYELESAIAN", 11, UIKit.Accent, 18, 14, 482, TextAnchor.UpperLeft, true);
        rightBoxLine2 = WrapLabel(UIKit.Label(rightBox2.transform, "", 13, UIKit.Text, 18, 40, 482), 482f, 58f);

        rightMeta = UIKit.Label(rightRt, "", 12, UIKit.Muted, 0, 558, 300);

        primaryActionBtn = UIKit.ClickArea(rightRt, "btn-primary", 230, 40, 0, 456);
        primaryActionBg = UIKit.Rect(primaryActionBtn.transform, "bg", 230, 40, 0, 0, UIKit.Accent, 10f);
        primaryActionLbl = UIKit.Label(primaryActionBtn.transform, "Klaim Hadiah", 13, UIKit.Ground, 0, 11, 230, TextAnchor.UpperCenter, true);
        primaryActionBtn.onClick.AddListener(OnPrimaryAction);

        prevPageBtn = UIKit.ClickArea(rightRt, "btn-prev-page", 116, 34, 286, 550);
        UIKit.Rect(prevPageBtn.transform, "bg", 116, 34, 0, 0, UIKit.Raised, 8f);
        UIKit.Label(prevPageBtn.transform, "< Sebelumnya", 12, UIKit.Text, 0, 8, 116, TextAnchor.UpperCenter);
        prevPageBtn.onClick.AddListener(() => { storyPageIndex = Mathf.Max(0, storyPageIndex - 1); Refresh(); });

        nextPageBtn = UIKit.ClickArea(rightRt, "btn-next-page", 116, 34, 408, 550);
        UIKit.Rect(nextPageBtn.transform, "bg", 116, 34, 0, 0, UIKit.Raised, 8f);
        UIKit.Label(nextPageBtn.transform, "Berikutnya >", 12, UIKit.Text, 0, 8, 116, TextAnchor.UpperCenter);
        nextPageBtn.onClick.AddListener(() => { storyPageIndex++; Refresh(); });
    }

    public void Refresh()
    {
        if (modalRoot == null || !IsOpen) return;

        bool isQ = activeTab == PasarBookTab.Quest;
        bool isS = activeTab == PasarBookTab.Story;
        bool isM = activeTab == PasarBookTab.Memory;
        tabQuestBg.color = isQ ? UIKit.Accent : UIKit.Raised;
        tabQuestLbl.color = isQ ? UIKit.Ground : UIKit.Text;
        tabStoryBg.color = isS ? UIKit.Accent : UIKit.Raised;
        tabStoryLbl.color = isS ? UIKit.Ground : UIKit.Text;
        tabMemBg.color = isM ? UIKit.Accent : UIKit.Raised;
        tabMemLbl.color = isM ? UIKit.Ground : UIKit.Text;
        if (MemoryFragmentManager.Instance != null)
            tabMemLbl.text = $"Memori ({MemoryFragmentManager.Instance.DiscoveredCount}/{MemoryFragmentManager.Instance.TotalCount})";

        foreach (var go in leftItems) Destroy(go);
        leftItems.Clear();

        if (isQ) RenderQuestTab();
        else if (isS) RenderStoryTab();
        else RenderMemoryTab();
    }

    void RenderQuestTab()
    {
        var qm = QuestManager.Instance;
        var all = qm != null ? qm.GetAllStates() : new List<QuestRuntimeState>();

        if (string.IsNullOrEmpty(selectedQuestId) && all.Count > 0)
        {
            foreach (var st in all)
                if (st.status == QuestStatus.Active || st.status == QuestStatus.ReadyToClaim)
                { selectedQuestId = st.data.questId; break; }
            if (string.IsNullOrEmpty(selectedQuestId)) selectedQuestId = all[0].data.questId;
        }

        leftItems.Add(UIKit.Label(leftListRt, "DAFTAR MISI PASAR SPIRITUAL", 12, UIKit.Accent, 0, 0, 526, TextAnchor.UpperLeft, true).gameObject);

        float y = 32f;
        QuestRuntimeState selectedState = null;
        foreach (var st in all)
        {
            bool sel = st.data.questId == selectedQuestId;
            if (sel) selectedState = st;

            var row = UIKit.ClickArea(leftListRt, "qrow-" + st.data.questId, 526, 68, 0, y);
            UIKit.Rect(row.transform, "bg", 526, 68, 0, 0, sel ? UIKit.Raised : new Color(0.055f, 0.082f, 0.063f, 0.85f), 10f);
            UIKit.Label(row.transform, st.data.title, 15, sel || st.status != QuestStatus.Locked ? UIKit.Text : UIKit.Muted, 16, 12, 494, TextAnchor.UpperLeft, true);
            UIKit.Label(row.transform, FormatStatus(st), 12, st.status == QuestStatus.ReadyToClaim ? UIKit.Accent : UIKit.Muted, 16, 36, 494);
            string qid = st.data.questId;
            row.onClick.AddListener(() => { selectedQuestId = qid; Refresh(); });
            leftItems.Add(row.gameObject);
            y += 78f;
        }

        prevPageBtn.gameObject.SetActive(false);
        nextPageBtn.gameObject.SetActive(false);
        rightMeta.text = "";

        if (selectedState == null || selectedState.data == null)
        {
            rightEyebrow.text = "MISI PASAR";
            rightTitle.text = "Belum ada misi aktif";
            rightBody.text = "";
            rightBox1.SetActive(false);
            rightBox2.SetActive(false);
            primaryActionBtn.gameObject.SetActive(false);
            return;
        }

        var d = selectedState.data;
        rightEyebrow.text = $"MISI · PEMBERI: {(string.IsNullOrEmpty(d.giverId) ? "Kitsune" : d.giverId.ToUpperInvariant())}";
        rightTitle.text = d.title;
        rightBody.rectTransform.sizeDelta = new Vector2(518f, 132f);
        rightBody.text = d.description;

        rightBox1.SetActive(true);
        rightBox2.SetActive(true);
        primaryActionBtn.gameObject.SetActive(true);

        var objLines = new List<string>();
        if (d.objectives != null)
        {
            for (int i = 0; i < d.objectives.Length; i++)
            {
                var o = d.objectives[i];
                int cur = selectedState.counts[i];
                int tgt = Mathf.Max(1, o.targetCount);
                string mark = cur >= tgt ? "[✓]" : "[  ]";
                objLines.Add($"{mark}  {o.description}  ({cur}/{tgt})");
            }
        }
        rightBoxLine1.text = string.Join("\n", objLines.ToArray());

        string unlockLine = (d.rewardUnlockLabels != null && d.rewardUnlockLabels.Length > 0)
            ? "\n• Membuka di Katalog: " + string.Join(", ", d.rewardUnlockLabels)
            : "";
        rightBoxLine2.text = $"• +{d.rewardEnergy} Energi Spiritual (modal bangun pasar){unlockLine}";

        if (selectedState.status == QuestStatus.ReadyToClaim)
        {
            primaryActionBg.color = UIKit.Accent;
            primaryActionLbl.color = UIKit.Ground;
            primaryActionLbl.text = "Klaim Hadiah Sekarang";
            primaryActionBtn.interactable = true;
        }
        else if (selectedState.status == QuestStatus.Completed)
        {
            primaryActionBg.color = UIKit.Raised;
            primaryActionLbl.color = UIKit.Accent;
            primaryActionLbl.text = "Hadiah Sudah Diklaim ✓";
            primaryActionBtn.interactable = false;
        }
        else
        {
            primaryActionBg.color = UIKit.Raised;
            primaryActionLbl.color = UIKit.Muted;
            primaryActionLbl.text = selectedState.status == QuestStatus.Locked ? "Misi Terkunci" : "Selesaikan Objective untuk Klaim";
            primaryActionBtn.interactable = false;
        }
    }

    void RenderStoryTab()
    {
        var sm = StoryManager.Instance;
        var chapters = sm != null ? sm.GetAllChapters() : new List<StoryChapterData>();
        if (string.IsNullOrEmpty(selectedChapterId) && chapters.Count > 0)
            selectedChapterId = chapters[0].chapterId;

        leftItems.Add(UIKit.Label(leftListRt, "THE LAST LANTERN · LORE BOOK", 12, UIKit.Accent, 0, 0, 526, TextAnchor.UpperLeft, true).gameObject);

        float y = 32f;
        StoryChapterData selChap = null;
        ChapterStatus selStatus = ChapterStatus.Locked;
        foreach (var ch in chapters)
        {
            var st = sm.GetChapterStatus(ch.chapterId);
            bool sel = ch.chapterId == selectedChapterId;
            if (sel) { selChap = ch; selStatus = st; }

            bool unlocked = st != ChapterStatus.Locked;
            var row = UIKit.ClickArea(leftListRt, "crow-" + ch.chapterId, 526, 56, 0, y);
            UIKit.Rect(row.transform, "bg", 526, 56, 0, 0, sel ? UIKit.Raised : new Color(0.055f, 0.082f, 0.063f, 0.85f), 8f);
            UIKit.Label(row.transform, ch.title, 13, unlocked ? UIKit.Text : UIKit.Muted, 14, 18, 370, TextAnchor.UpperLeft, unlocked);

            string tag = !unlocked ? "Terkunci" : (sm.IsChapterRead(ch.chapterId) ? "Dibaca" : "Dibuka · Baru");
            UIKit.Label(row.transform, tag, 11, unlocked ? UIKit.Accent : UIKit.Muted, 390, 20, 122, TextAnchor.UpperRight, unlocked);
            string cid = ch.chapterId;
            row.onClick.AddListener(() => { selectedChapterId = cid; storyPageIndex = 0; Refresh(); });
            leftItems.Add(row.gameObject);
            y += 64f;
        }

        rightBox1.SetActive(false);
        rightBox2.SetActive(false);

        if (selChap == null) return;

        bool canRead = selStatus != ChapterStatus.Locked;
        rightEyebrow.text = canRead ? selChap.title.ToUpperInvariant() : "BAB TERKUNCI";
        rightTitle.text = canRead ? "Kisah Pasar Spiritual" : selChap.title;

        if (!canRead)
        {
            rightBody.text = $"{selChap.summary}\n\nSelesaikan misi pada bab sebelumnya untuk membuka halaman ini.";
            rightMeta.text = "Status: Terkunci";
            prevPageBtn.gameObject.SetActive(false);
            nextPageBtn.gameObject.SetActive(false);
            primaryActionBtn.gameObject.SetActive(false);
            return;
        }

        int pageCount = selChap.pages != null && selChap.pages.Length > 0 ? selChap.pages.Length : 1;
        storyPageIndex = Mathf.Clamp(storyPageIndex, 0, pageCount - 1);
        rightBody.rectTransform.sizeDelta = new Vector2(518f, 400f);
        rightBody.text = (selChap.pages != null && selChap.pages.Length > 0) ? selChap.pages[storyPageIndex] : selChap.summary;

        bool isRead = sm.IsChapterRead(selChap.chapterId);
        rightMeta.text = $"Halaman {storyPageIndex + 1} / {pageCount} · Status: {(isRead ? "Sudah Dibaca" : "Belum Dibaca")}";

        prevPageBtn.gameObject.SetActive(pageCount > 1);
        nextPageBtn.gameObject.SetActive(pageCount > 1);
        prevPageBtn.interactable = storyPageIndex > 0;
        nextPageBtn.interactable = storyPageIndex < pageCount - 1;

        primaryActionBtn.gameObject.SetActive(true);
        ((RectTransform)primaryActionBtn.transform).anchoredPosition = new Vector2(0f, -490f);
        primaryActionBg.color = isRead ? UIKit.Raised : UIKit.Accent;
        primaryActionLbl.color = isRead ? UIKit.Accent : UIKit.Ground;
        primaryActionLbl.text = isRead ? "Sudah Dibaca ✓" : "Tandai Sudah Dibaca";
        primaryActionBtn.interactable = !isRead;
    }

    void RenderMemoryTab()
    {
        var mm = MemoryFragmentManager.Instance;
        var list = mm != null ? mm.GetAll() : new List<MemoryFragmentEntry>();
        if (string.IsNullOrEmpty(selectedMemoryId) && list.Count > 0)
            selectedMemoryId = list[0].id;

        leftItems.Add(UIKit.Label(leftListRt, "FRAGMEN KENANGAN (OPSIONAL)", 12, UIKit.Accent, 0, 0, 526, TextAnchor.UpperLeft, true).gameObject);

        float y = 32f;
        MemoryFragmentEntry selMem = null;
        foreach (var f in list)
        {
            bool sel = f.id == selectedMemoryId;
            if (sel) selMem = f;
            var row = UIKit.ClickArea(leftListRt, "mrow-" + f.id, 526, 68, 0, y);
            UIKit.Rect(row.transform, "bg", 526, 68, 0, 0, sel ? UIKit.Raised : new Color(0.055f, 0.082f, 0.063f, 0.85f), 10f);
            UIKit.Label(row.transform, f.discovered ? f.title : "??? (Belum Ditemukan)", 15, f.discovered ? UIKit.Text : UIKit.Muted, 16, 12, 494, TextAnchor.UpperLeft, f.discovered);
            UIKit.Label(row.transform, f.discovered ? "Terungkap" : f.hint, 12, f.discovered ? UIKit.Accent : UIKit.Muted, 16, 36, 494);
            string mid = f.id;
            row.onClick.AddListener(() => { selectedMemoryId = mid; Refresh(); });
            leftItems.Add(row.gameObject);
            y += 78f;
        }

        rightBox1.SetActive(false);
        rightBox2.SetActive(false);
        prevPageBtn.gameObject.SetActive(false);
        nextPageBtn.gameObject.SetActive(false);
        primaryActionBtn.gameObject.SetActive(false);

        if (selMem == null) return;
        rightEyebrow.text = "FRAGMEN KENANGAN · LORE OPSIONAL";
        rightTitle.text = selMem.discovered ? selMem.title : "Kenangan Tersembunyi";
        rightBody.rectTransform.sizeDelta = new Vector2(518f, 400f);
        rightBody.text = selMem.discovered ? selMem.loreText : $"Petunjuk: {selMem.hint}\n\nFragmen kenangan bersifat opsional dan memperkaya kisah Pasar Spiritual.";
        rightMeta.text = selMem.discovered ? "Status: Terungkap" : "Status: Tersembunyi";
    }

    void OnPrimaryAction()
    {
        if (activeTab == PasarBookTab.Quest)
        {
            if (QuestManager.Instance != null && QuestManager.Instance.ClaimReward(selectedQuestId, CurrencyManager.Instance))
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxId.Upgrade);
                Refresh();
                if (QuestTrackerUI.Instance != null) QuestTrackerUI.Instance.Refresh();
            }
        }
        else
        {
            if (StoryManager.Instance != null)
            {
                StoryManager.Instance.MarkChapterRead(selectedChapterId);
                Refresh();
            }
        }
    }

    static Text WrapLabel(Text t, float w, float h)
    {
        if (t == null) return null;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        t.lineSpacing = 1.2f;
        t.rectTransform.sizeDelta = new Vector2(w, h);
        return t;
    }

    static string FormatStatus(QuestRuntimeState st)
    {
        return st.status switch
        {
            QuestStatus.ReadyToClaim => "Siap Diklaim! · Klik untuk klaim hadiah",
            QuestStatus.Active => "Aktif",
            QuestStatus.Completed => "Selesai ✓",
            QuestStatus.Available => "Tersedia",
            _ => "Terkunci · Selesaikan misi sebelumnya"
        };
    }
}
