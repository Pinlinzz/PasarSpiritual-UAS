using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Compact HUD Quest Tracker displaying active chapter, quest objectives,
/// and reward claim button (Task 5F).
/// </summary>
public class QuestTrackerUI : MonoBehaviour
{
    public static QuestTrackerUI Instance { get; private set; }

    RectTransform cardRt;
    Text chapterText;
    Text questTitleText;
    Text objectivesText;
    Button claimBtn;
    Text claimText;
    Button storyBtn;
    bool built;
    string trackedQuestId;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnEnable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestActivated += OnQuestChanged;
            QuestManager.Instance.OnQuestProgressChanged += OnQuestChanged;
            QuestManager.Instance.OnQuestCompleted += OnQuestChanged;
        }
        if (StoryManager.Instance != null)
        {
            StoryManager.Instance.OnChapterStarted += OnQuestChanged;
            StoryManager.Instance.OnChapterCompleted += OnQuestChanged;
        }
    }

    void OnDisable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestActivated -= OnQuestChanged;
            QuestManager.Instance.OnQuestProgressChanged -= OnQuestChanged;
            QuestManager.Instance.OnQuestCompleted -= OnQuestChanged;
        }
        if (StoryManager.Instance != null)
        {
            StoryManager.Instance.OnChapterStarted -= OnQuestChanged;
            StoryManager.Instance.OnChapterCompleted -= OnQuestChanged;
        }
    }

    void OnQuestChanged(string _) => Refresh();

    void Update()
    {
        var session = GameSession.Instance;
        var cm = CurrencyManager.Instance;
        bool over = cm != null && (cm.Won || cm.Lost);
        bool show = session != null && session.Started && !over;

        if (!built && show) EnsureUI();
        if (cardRt != null)
        {
            if (cardRt.gameObject.activeSelf != show)
            {
                cardRt.gameObject.SetActive(show);
                if (show) Refresh();
            }
        }
    }

    public void Refresh()
    {
        if (!built) EnsureUI();
        if (cardRt == null) return;

        var sm = StoryManager.Instance;
        var qm = QuestManager.Instance;
        if (sm == null || qm == null) return;

        if (sm.StoryCompleted)
        {
            chapterText.text = "Kisah Selesai";
            questTitleText.text = "Lentera Abadi Menyala";
            objectivesText.text = "Semua bab The Last Lantern telah selesai!";
            if (claimBtn != null) claimBtn.gameObject.SetActive(false);
            trackedQuestId = null;
            return;
        }

        var activeQuests = qm.GetActiveQuests();
        if (activeQuests.Count == 0)
        {
            chapterText.text = "The Last Lantern";
            questTitleText.text = "Menunggu tugas berikutnya...";
            objectivesText.text = "";
            if (claimBtn != null) claimBtn.gameObject.SetActive(false);
            trackedQuestId = null;
            return;
        }

        var q = activeQuests[0];
        trackedQuestId = q.data.questId;

        string chTitle = TheLastLanternCampaign.GetChapterTitle(sm.CurrentChapterId);
        chapterText.text = string.IsNullOrEmpty(chTitle) ? "The Last Lantern" : chTitle;
        questTitleText.text = q.data.title;

        var sb = new StringBuilder();
        if (q.data.objectives != null)
        {
            for (int i = 0; i < q.data.objectives.Length; i++)
            {
                var obj = q.data.objectives[i];
                int target = Mathf.Max(1, obj.targetCount);
                int cur = Mathf.Clamp(q.counts[i], 0, target);
                string mark = cur >= target ? "[v]" : "[ ]";
                sb.AppendLine($"{mark} {obj.description} ({cur}/{target})");
            }
        }
        objectivesText.text = sb.ToString().TrimEnd();

        bool canClaim = q.status == QuestStatus.ReadyToClaim;
        if (claimBtn != null)
        {
            claimBtn.gameObject.SetActive(canClaim);
            if (canClaim && claimText != null)
                claimText.text = $"Klaim +{q.data.rewardEnergy} Energi";
        }
    }

    void EnsureUI()
    {
        if (built) return;
        var hudGo = GameObject.Find("HUD Canvas");
        var canvas = hudGo != null ? hudGo.GetComponent<Canvas>() : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        built = true;

        cardRt = UIKit.Anchored((RectTransform)canvas.transform, "quest-tracker",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -140f), new Vector2(292f, 134f));
        UIKit.Plate(cardRt, "plate", 292, 134, 0, 0, 0.72f).transform.SetAsFirstSibling();

        chapterText = UIKit.Label(cardRt, "The Last Lantern", 11, UIKit.Accent, 14, 10, 180, TextAnchor.UpperLeft, true);
        var bookBtn = UIKit.ClickArea(cardRt, "btn-book-open", 62, 20, 156, 8);
        UIKit.Rect(bookBtn.transform, "bg", 62, 20, 0, 0, UIKit.Raised, 6f);
        UIKit.Label(bookBtn.transform, "[J] Buku", 10, UIKit.Accent, 0, 3, 62, TextAnchor.UpperCenter, true);
        bookBtn.onClick.AddListener(() =>
        {
            if (PasarBookUI.Instance != null) PasarBookUI.Instance.Open(PasarBookTab.Quest);
        });

        storyBtn = UIKit.ClickArea(cardRt, "btn-story-info", 56, 20, 224, 8);
        UIKit.Rect(storyBtn.transform, "bg", 56, 20, 0, 0, UIKit.Raised, 6f);
        UIKit.Label(storyBtn.transform, "Kisah", 10, UIKit.Text, 0, 3, 56, TextAnchor.UpperCenter, true);
        storyBtn.onClick.AddListener(() =>
        {
            if (string.IsNullOrEmpty(trackedQuestId) || QuestManager.Instance == null || StoryDialogueUI.Instance == null) return;
            var st = QuestManager.Instance.GetState(trackedQuestId);
            if (st != null && st.data != null)
                StoryDialogueUI.Instance.Show(StoryDialogueUI.FormatSpeaker(st.data.giverId), st.data.openingDialogue);
        });

        questTitleText = UIKit.Label(cardRt, "Tugas Aktif", 13, UIKit.Text, 14, 28, 264, TextAnchor.UpperLeft, true);
        objectivesText = UIKit.Label(cardRt, "", 11, UIKit.Muted, 14, 50, 264);

        claimBtn = UIKit.ClickArea(cardRt, "btn-claim-quest", 264, 26, 14, 98);
        UIKit.Rect(claimBtn.transform, "bg", 264, 26, 0, 0, UIKit.Accent, 10f);
        claimText = UIKit.Label(claimBtn.transform, "Klaim Hadiah", 11, UIKit.Ground, 0, 6, 264, TextAnchor.UpperCenter, true);
        claimBtn.onClick.AddListener(() =>
        {
            if (string.IsNullOrEmpty(trackedQuestId) || QuestManager.Instance == null) return;
            var st = QuestManager.Instance.GetState(trackedQuestId);
            if (QuestManager.Instance.ClaimReward(trackedQuestId, CurrencyManager.Instance))
            {
                if (st != null && st.data != null && StoryDialogueUI.Instance != null && !string.IsNullOrEmpty(st.data.completionDialogue))
                    StoryDialogueUI.Instance.Show(StoryDialogueUI.FormatSpeaker(st.data.giverId), st.data.completionDialogue);
                Refresh();
            }
        });
        claimBtn.gameObject.SetActive(false);
        cardRt.gameObject.SetActive(false);
    }
}
