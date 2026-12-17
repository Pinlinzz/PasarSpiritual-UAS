using System;
using System.Collections.Generic;
using UnityEngine;

public enum ChapterStatus
{
    Locked,
    Available,
    Active,
    Completed
}

/// <summary>
/// Manages "The Last Lantern" Prologue and Chapters 1..5 progression (Phase 5C).
/// </summary>
public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance { get; private set; }

    [SerializeField] StoryChapterData[] chapters = new StoryChapterData[0];

    readonly Dictionary<string, StoryChapterData> chapterMap = new Dictionary<string, StoryChapterData>();
    readonly Dictionary<string, ChapterStatus> chapterStatuses = new Dictionary<string, ChapterStatus>();
    readonly List<string> chapterOrder = new List<string>();
    readonly HashSet<string> completedMilestones = new HashSet<string>();
    readonly HashSet<string> readChapters = new HashSet<string>();

    QuestManager questManager;

    public string CurrentChapterId { get; private set; }
    public bool StoryCompleted { get; private set; }

    public event Action<string> OnChapterUnlocked;
    public event Action<string> OnChapterStarted;
    public event Action<string> OnChapterCompleted;
    public event Action OnStoryCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (chapters != null && chapters.Length > 0 && chapterMap.Count == 0)
            Initialize(chapters, QuestManager.Instance);
    }

    public void Initialize(StoryChapterData[] chapterDefs, QuestManager qm)
    {
        chapters = chapterDefs ?? new StoryChapterData[0];
        if (questManager != null) questManager.OnQuestCompleted -= HandleQuestCompleted;
        questManager = qm;
        if (questManager != null) questManager.OnQuestCompleted += HandleQuestCompleted;

        chapterMap.Clear();
        chapterStatuses.Clear();
        chapterOrder.Clear();
        completedMilestones.Clear();
        readChapters.Clear();
        CurrentChapterId = null;
        StoryCompleted = false;

        foreach (var ch in chapters)
        {
            if (ch == null || string.IsNullOrEmpty(ch.chapterId) || chapterMap.ContainsKey(ch.chapterId)) continue;
            chapterMap[ch.chapterId] = ch;
            chapterStatuses[ch.chapterId] = ChapterStatus.Locked;
            chapterOrder.Add(ch.chapterId);
        }

        EvaluateProgression();
    }

    void OnDestroy()
    {
        if (questManager != null) questManager.OnQuestCompleted -= HandleQuestCompleted;
    }

    void HandleQuestCompleted(string questId) => EvaluateProgression();

    public ChapterStatus GetChapterStatus(string chapterId)
        => chapterStatuses.TryGetValue(chapterId, out var st) ? st : ChapterStatus.Locked;

    public bool HasMilestone(string milestoneId)
        => !string.IsNullOrEmpty(milestoneId) && completedMilestones.Contains(milestoneId);

    public List<StoryChapterData> GetAllChapters()
    {
        var list = new List<StoryChapterData>();
        foreach (var id in chapterOrder) list.Add(chapterMap[id]);
        return list;
    }

    public StoryChapterData GetChapter(string chapterId)
        => !string.IsNullOrEmpty(chapterId) && chapterMap.TryGetValue(chapterId, out var ch) ? ch : null;

    public bool IsChapterRead(string chapterId)
        => !string.IsNullOrEmpty(chapterId) && readChapters.Contains(chapterId);

    public void MarkChapterRead(string chapterId)
    {
        if (!string.IsNullOrEmpty(chapterId)) readChapters.Add(chapterId);
    }

    public bool HasUnreadUnlockedChapter()
    {
        foreach (var id in chapterOrder)
        {
            var st = chapterStatuses[id];
            if ((st == ChapterStatus.Active || st == ChapterStatus.Available || st == ChapterStatus.Completed) &&
                !readChapters.Contains(id))
                return true;
        }
        return false;
    }

    public bool CanUnlockChapter(string chapterId)
    {
        if (!chapterMap.TryGetValue(chapterId, out var ch)) return false;
        if (string.IsNullOrEmpty(ch.prerequisiteChapterId)) return true;
        return GetChapterStatus(ch.prerequisiteChapterId) == ChapterStatus.Completed;
    }

    public bool StartChapter(string chapterId)
    {
        if (!chapterMap.TryGetValue(chapterId, out var ch)) return false;
        if (GetChapterStatus(chapterId) != ChapterStatus.Available) return false;

        chapterStatuses[chapterId] = ChapterStatus.Active;
        CurrentChapterId = chapterId;
        OnChapterStarted?.Invoke(chapterId);
        EvaluateProgression();
        return true;
    }

    public void EvaluateProgression()
    {
        bool progressMade = true;
        while (progressMade)
        {
            progressMade = false;
            foreach (var id in chapterOrder)
            {
                var st = chapterStatuses[id];
                if (st == ChapterStatus.Locked && CanUnlockChapter(id))
                {
                    chapterStatuses[id] = ChapterStatus.Available;
                    OnChapterUnlocked?.Invoke(id);
                    if (string.IsNullOrEmpty(CurrentChapterId))
                    {
                        chapterStatuses[id] = ChapterStatus.Active;
                        CurrentChapterId = id;
                        OnChapterStarted?.Invoke(id);
                    }
                    progressMade = true;
                }

                if (chapterStatuses[id] == ChapterStatus.Active && AreChapterQuestsCompleted(chapterMap[id]))
                {
                    chapterStatuses[id] = ChapterStatus.Completed;
                    if (CurrentChapterId == id) CurrentChapterId = null;
                    if (!string.IsNullOrEmpty(chapterMap[id].storyMilestoneId))
                        completedMilestones.Add(chapterMap[id].storyMilestoneId);
                    OnChapterCompleted?.Invoke(id);
                    progressMade = true;
                }
            }
        }

        if (!StoryCompleted && chapterOrder.Count > 0)
        {
            bool allDone = true;
            foreach (var id in chapterOrder)
                if (chapterStatuses[id] != ChapterStatus.Completed) { allDone = false; break; }
            if (allDone)
            {
                StoryCompleted = true;
                OnStoryCompleted?.Invoke();
            }
        }
    }

    bool AreChapterQuestsCompleted(StoryChapterData ch)
    {
        if (ch == null || ch.requiredQuestIds == null || ch.requiredQuestIds.Length == 0) return false;
        if (questManager == null) return false;
        foreach (var qid in ch.requiredQuestIds)
        {
            if (string.IsNullOrEmpty(qid)) continue;
            if (!questManager.IsCompleted(qid)) return false;
        }
        return true;
    }

    public StorySaveSnapshot ExportState()
    {
        var snap = new StorySaveSnapshot { currentChapterId = CurrentChapterId };
        foreach (var id in chapterOrder)
            if (chapterStatuses[id] == ChapterStatus.Completed)
                snap.completedChapterIds.Add(id);
        foreach (var m in completedMilestones)
            snap.completedMilestones.Add(m);
        foreach (var r in readChapters)
            snap.readChapterIds.Add(r);
        return snap;
    }

    public void ImportState(StorySaveSnapshot snap)
    {
        if (snap == null) return;
        completedMilestones.Clear();
        if (snap.completedMilestones != null)
            foreach (var m in snap.completedMilestones) completedMilestones.Add(m);
        readChapters.Clear();
        if (snap.readChapterIds != null)
            foreach (var r in snap.readChapterIds) readChapters.Add(r);

        var doneSet = new HashSet<string>(snap.completedChapterIds ?? new List<string>());
        foreach (var id in chapterOrder)
            chapterStatuses[id] = doneSet.Contains(id) ? ChapterStatus.Completed : ChapterStatus.Locked;

        CurrentChapterId = snap.currentChapterId;
        if (!string.IsNullOrEmpty(CurrentChapterId) && chapterStatuses.ContainsKey(CurrentChapterId) &&
            chapterStatuses[CurrentChapterId] != ChapterStatus.Completed)
        {
            chapterStatuses[CurrentChapterId] = ChapterStatus.Active;
        }
        EvaluateProgression();
    }
}
