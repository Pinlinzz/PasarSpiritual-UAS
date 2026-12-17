using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bootstraps "The Last Lantern" Prologue + Chapters 1..5 in GameplayDemo.unity,
/// connects StoryManager to QuestManager auto-activation, and drives opening dialogue (Task 5G/5H).
/// </summary>
public class TheLastLanternCampaign : MonoBehaviour
{
    public static TheLastLanternCampaign Instance { get; private set; }

    [SerializeField] StoryChapterData[] serializedChapters;
    [SerializeField] QuestData[] serializedQuests;

    public static readonly string[] StoryBackstoryPages =
    {
        "Dahulu kala, di persimpangan antara alam fana dan alam baka, berdirilah Pasar Spiritual—tempat persinggahan hangat bagi para roh leluhur dan pengelana Nusantara.",
        "Namun seiring waktu, manusia mulai melupakan tradisi sesaji dan doa. Kabut kelupaan turun menyelimuti Lembah Suci, membuat kios-kios sunyi dan para roh kehilangan arah pulang.",
        "Kini hanya tersisa satu Lentera Terakhir yang nyalanya hampir padam. Sebagai penjaga pasar yang baru, bangunlah Stand Sesaji dan nyalakan kembali kehangatan Pasar Spiritual!"
    };

    static readonly Dictionary<string, string> ChapterTitles = new Dictionary<string, string>
    {
        ["ch_prologue"] = "Prolog: Lentera Terakhir",
        ["ch_1"] = "Bab 1: Langkah Roh Pertama",
        ["ch_2"] = "Bab 2: Aroma Dupa & Batik",
        ["ch_3"] = "Bab 3: Harmoni Kolam & Alam",
        ["ch_4"] = "Bab 4: Gerbang Lembah Suci",
        ["ch_5"] = "Bab 5: Lentera Abadi"
    };

    readonly Dictionary<string, string[]> chapterQuests = new Dictionary<string, string[]>();
    QuestManager questMgr;
    StoryManager storyMgr;
    bool initialized;
    bool openingShownForSession;

    public static string GetChapterTitle(string chapterId)
        => !string.IsNullOrEmpty(chapterId) && ChapterTitles.TryGetValue(chapterId, out var t) ? t : "";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        EnsureInitialized();
        if (GameSession.Instance != null)
            GameSession.Instance.OnStarted += HandleSessionStarted;
    }

    void OnDestroy()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.OnStarted -= HandleSessionStarted;
        if (StoryManager.Instance != null)
            StoryManager.Instance.OnChapterStarted -= HandleChapterStarted;
        if (QuestManager.Instance != null)
            QuestManager.Instance.OnQuestCompleted -= HandleQuestCompleted;
    }

    public void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;

        questMgr = GetComponent<QuestManager>() ?? QuestManager.Instance ?? FindFirstObjectByType<QuestManager>();
        storyMgr = GetComponent<StoryManager>() ?? StoryManager.Instance ?? FindFirstObjectByType<StoryManager>();
        if (questMgr == null) questMgr = gameObject.AddComponent<QuestManager>();
        if (storyMgr == null) storyMgr = gameObject.AddComponent<StoryManager>();

        StoryChapterData[] chDefs = serializedChapters;
        QuestData[] qDefs = serializedQuests;
        if (chDefs == null || chDefs.Length == 0 || qDefs == null || qDefs.Length == 0)
            BuildDefaultCampaign(out chDefs, out qDefs);

        chapterQuests.Clear();
        foreach (var ch in chDefs)
            if (ch != null && !string.IsNullOrEmpty(ch.chapterId))
                chapterQuests[ch.chapterId] = ch.requiredQuestIds ?? new string[0];

        questMgr.BindSystems(CurrencyManager.Instance, MarketState.Instance);
        questMgr.Initialize(qDefs);
        storyMgr.Initialize(chDefs, questMgr);

        storyMgr.OnChapterStarted += HandleChapterStarted;
        questMgr.OnQuestCompleted += HandleQuestCompleted;

        ActivateCurrentChapterQuests();
    }

    void HandleSessionStarted()
    {
        EnsureInitialized();
        ActivateCurrentChapterQuests();
        if (QuestTrackerUI.Instance != null) QuestTrackerUI.Instance.Refresh();

        if (!openingShownForSession && StoryDialogueUI.Instance != null && QuestManager.Instance != null)
        {
            openingShownForSession = true;
            var active = QuestManager.Instance.GetActiveQuests();
            if (active.Count > 0 && active[0].data != null)
                StoryDialogueUI.Instance.Show(StoryDialogueUI.FormatSpeaker(active[0].data.giverId), active[0].data.openingDialogue);
        }
    }

    void HandleChapterStarted(string chapterId)
    {
        ActivateCurrentChapterQuests();
        if (QuestTrackerUI.Instance != null) QuestTrackerUI.Instance.Refresh();
    }

    void HandleQuestCompleted(string _)
    {
        ActivateCurrentChapterQuests();
        if (QuestTrackerUI.Instance != null) QuestTrackerUI.Instance.Refresh();
    }

    public void ActivateCurrentChapterQuests()
    {
        if (storyMgr == null || questMgr == null || string.IsNullOrEmpty(storyMgr.CurrentChapterId)) return;
        if (!chapterQuests.TryGetValue(storyMgr.CurrentChapterId, out var qids)) return;

        foreach (var qid in qids)
        {
            var st = questMgr.GetState(qid);
            if (st != null && st.status == QuestStatus.Available)
                questMgr.StartQuest(qid);
        }
    }

    public static void BuildDefaultCampaign(out StoryChapterData[] chapters, out QuestData[] quests)
    {
        QuestData MakeQuest(string id, string title, string giver, string openDlg, string doneDlg, int reward, string[] unlocks, string[] prereqs, params QuestObjectiveData[] objs)
        {
            var q = ScriptableObject.CreateInstance<QuestData>();
            q.questId = id;
            q.title = title;
            q.description = openDlg;
            q.giverId = giver;
            q.openingDialogue = openDlg;
            q.completionDialogue = doneDlg;
            q.rewardEnergy = reward;
            q.rewardUnlockLabels = unlocks ?? new string[0];
            q.prerequisiteQuestIds = prereqs ?? new string[0];
            q.objectives = objs ?? new QuestObjectiveData[0];
            return q;
        }

        StoryChapterData MakeChapter(string id, string title, string pre, string milestone, string[] pages, params string[] reqQuests)
        {
            var c = ScriptableObject.CreateInstance<StoryChapterData>();
            c.chapterId = id;
            c.title = title;
            c.summary = pages != null && pages.Length > 0 ? pages[0] : title;
            c.pages = pages ?? new string[0];
            c.prerequisiteChapterId = pre;
            c.storyMilestoneId = milestone;
            c.requiredQuestIds = reqQuests ?? new string[0];
            return c;
        }

        quests = new[]
        {
            MakeQuest("q_prolog_1", "Nyalakan Kembali Pasar", "kitsune",
                "Selamat datang kembali, penjaga pasar. Malam mulai turun dan lentera terakhir hampir padam. Bangunlah sebuah Stand Sesaji dan pastikan pasar terbuka!",
                "Cahaya pertama mulai menyala! Roh-roh di sekitar lembah sudah merasakan kehangatan pasarmu.",
                20, new[] { "Rumpun Bambu" }, null,
                new QuestObjectiveData { objectiveId = "o_stand", description = "Bangun Stand Sesaji", type = QuestObjectiveType.PlaceBuilding, targetKey = "Stand Sesaji", targetCount = 1 },
                new QuestObjectiveData { objectiveId = "o_open", description = "Pastikan Pasar Terbuka", type = QuestObjectiveType.OpenMarket, targetKey = "", targetCount = 1 }),

            MakeQuest("q_ch1_1", "Sambut Roh Leluhur", "roh_leluhur",
                "Kami mencium harum bunga sesaji dari kejauhan. Sapalah roh yang melintas dan layani dua pengunjung pertama malam ini.",
                "Terima kasih, penjaga muda. Pasar ini kembali terasa seperti rumah bagi kami.",
                25, new[] { "Bangku Roh" }, new[] { "q_prolog_1" },
                new QuestObjectiveData { objectiveId = "o_spirit", description = "Sapa Roh / Kitsune / Kodama", type = QuestObjectiveType.InteractSpirit, targetKey = "", targetCount = 1 },
                new QuestObjectiveData { objectiveId = "o_serve1", description = "Layani Pengunjung Roh", type = QuestObjectiveType.ServeVisitor, targetKey = "", targetCount = 2 }),

            MakeQuest("q_ch2_1", "Aroma Dupa & Peningkatan", "roh_pedagang",
                "Para roh pedagang mencari dupa harum. Dirikan Warung Dupa dan tingkatkan salah satu stan ke level berikutnya.",
                "Kualitas daganganmu luar biasa! Semakin banyak roh pedagang akan singgah kemari.",
                30, new[] { "Papan Petunjuk" }, new[] { "q_ch1_1" },
                new QuestObjectiveData { objectiveId = "o_dupa", description = "Bangun Warung Dupa", type = QuestObjectiveType.PlaceBuilding, targetKey = "Warung Dupa", targetCount = 1 },
                new QuestObjectiveData { objectiveId = "o_upg", description = "Upgrade Stan (Lv 2+)", type = QuestObjectiveType.UpgradeStall, targetKey = "", targetCount = 1 }),

            MakeQuest("q_ch3_1", "Harmoni Kolam & Alam", "kodama",
                "Klak-klak... Tambahkan Kolam Air untuk ikan koi dan perindah pasar hingga mencapai Appeal 20.",
                "Air yang jernih dan pepohonan membuat kami para Kodama dan Koi merasa damai.",
                35, new[] { "Pohon Lembah" }, new[] { "q_ch2_1" },
                new QuestObjectiveData { objectiveId = "o_kolam", description = "Bangun Kolam Air", type = QuestObjectiveType.PlaceBuilding, targetKey = "Kolam Air", targetCount = 1 },
                new QuestObjectiveData { objectiveId = "o_appeal", description = "Raih Total Appeal 20", type = QuestObjectiveType.ReachAppeal, targetKey = "", targetCount = 20 }),

            MakeQuest("q_ch4_1", "Perluas Lembah Suci", "kitsune",
                "Pasar kita makin ramai! Dorong kabut pembatas dengan memperluas lahan dan raih Level Pasar 2.",
                "Lahan baru telah terbuka! Jalan menuju Gerbang Suci kini menanti para pengunjung.",
                40, null, new[] { "q_ch3_1" },
                new QuestObjectiveData { objectiveId = "o_expand", description = "Perluas Lahan Pasar", type = QuestObjectiveType.ExpandArea, targetKey = "", targetCount = 1 },
                new QuestObjectiveData { objectiveId = "o_lv2", description = "Raih Level Pasar 2", type = QuestObjectiveType.ReachMarketLevel, targetKey = "", targetCount = 2 }),

            MakeQuest("q_ch5_1", "Lentera Abadi", "kitsune",
                "Babak penutup telah tiba. Layani 5 pengunjung dan capai target Energi Spiritual pertama untuk menyalakan Lentera Abadi!",
                "Lentera Abadi kini bersinar terang! Pasar Spiritual telah bangkit kembali sepenuhnya.",
                50, null, new[] { "q_ch4_1" },
                new QuestObjectiveData { objectiveId = "o_serve5", description = "Layani 5 Pengunjung", type = QuestObjectiveType.ServeVisitor, targetKey = "", targetCount = 5 },
                new QuestObjectiveData { objectiveId = "o_mile", description = "Capai Target Energi Pertama", type = QuestObjectiveType.ReachEnergyMilestone, targetKey = "", targetCount = 1 })
        };

        chapters = new[]
        {
            MakeChapter("ch_prologue", "Prolog: Lentera Terakhir", "", "ms_prologue", StoryBackstoryPages, "q_prolog_1"),
            MakeChapter("ch_1", "Bab 1: Langkah Roh Pertama", "ch_prologue", "ms_ch1",
                new[]
                {
                    "Begitu aroma sesaji pertama naik ke udara lembah, seekor rubah spirit berkalung kain emas melangkah mendekat dari balik kabut. Dialah Kitsune, penjaga lentera yang masih setia menunggu.",
                    "\"Sudah lama sekali tidak ada manusia yang menyalakan lentera di sini,\" bisiknya pelan. Satu per satu, roh leluhur mulai singgah—bukan hanya untuk sesaji, melainkan karena pasar ini kembali terasa seperti rumah."
                }, "q_ch1_1"),
            MakeChapter("ch_2", "Bab 2: Aroma Dupa & Batik", "ch_1", "ms_ch2",
                new[]
                {
                    "Kabar tentang pasar yang hangat menyebar hingga ke jalur perdagangan roh. Para Roh Pedagang datang membawa kenangan kain tenun dan kisah perjalanan panjang mereka.",
                    "Dengan mengepulnya asap dupa harum dan stan yang semakin tertata, keraguan lama di antara manusia dan spirit mulai mencair menjadi kepercayaan."
                }, "q_ch2_1"),
            MakeChapter("ch_3", "Bab 3: Harmoni Kolam & Alam", "ch_2", "ms_ch3",
                new[]
                {
                    "Kodama dan ikan koi mulai berdatangan ketika air jernih mengalir di tengah pasar. Suara gemericik air menenangkan jiwa-jiwa yang lelah berkelana.",
                    "Pasar ini bukan lagi sekadar deretan kios—ia berubah menjadi taman tempat dua dunia dapat duduk berdampingan tanpa rasa takut."
                }, "q_ch3_1"),
            MakeChapter("ch_4", "Bab 4: Gerbang Lembah Suci", "ch_3", "ms_ch4",
                new[]
                {
                    "Cahaya lentera kini cukup kuat untuk mendorong mundur kabut tebal di tepi lembah. Lahan baru terbuka, memperlihatkan bekas gerbang kuno yang dahulu menyambut ribuan pengunjung.",
                    "Namun semakin terang cahaya itu, semakin jelas pula kenangan tentang janji lama yang hampir terlupakan—bahwa pasar ini hanya bertahan selama penghuninya saling menjaga."
                }, "q_ch4_1"),
            MakeChapter("ch_5", "Bab 5: Lentera Abadi", "ch_4", "ms_ch5",
                new[]
                {
                    "Semua roh yang pernah tersesat kini berkumpul di bawah sinar lentera utama. Bukan keajaiban sesaat yang menghidupkan tempat ini, melainkan ketulusanmu melayani setiap tamu.",
                    "Lentera Abadi menyala penuh untuk pertama kalinya dalam berabad-abad. Pasar Spiritual kini resmi hidup kembali sebagai jembatan abadi dua dunia."
                }, "q_ch5_1")
        };
    }
}
