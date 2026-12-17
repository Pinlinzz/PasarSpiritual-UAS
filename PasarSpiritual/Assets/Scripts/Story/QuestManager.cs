using System;
using System.Collections.Generic;
using UnityEngine;

public enum QuestStatus
{
    Locked,
    Available,
    Active,
    ReadyToClaim,
    Completed
}

public class QuestRuntimeState
{
    public QuestData data;
    public QuestStatus status;
    public bool rewardClaimed;
    public int[] counts;

    public QuestRuntimeState(QuestData d)
    {
        data = d;
        status = QuestStatus.Locked;
        int len = d != null && d.objectives != null ? d.objectives.Length : 0;
        counts = new int[len];
    }

    public bool AllObjectivesMet()
    {
        if (data == null || data.objectives == null) return true;
        for (int i = 0; i < data.objectives.Length; i++)
        {
            int target = Mathf.Max(1, data.objectives[i].targetCount);
            if (counts[i] < target) return false;
        }
        return true;
    }
}

/// <summary>
/// Decoupled Quest lifecycle and objective tracker (Phase 5D/5E).
/// Listens only to GameplayEvents and prevents double-reward or threshold soft-locks.
/// </summary>
public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [SerializeField] QuestData[] questCatalog = new QuestData[0];

    readonly Dictionary<string, QuestRuntimeState> states = new Dictionary<string, QuestRuntimeState>();
    readonly List<string> orderedIds = new List<string>();
    readonly HashSet<string> unlockedLabels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    CurrencyManager boundCurrency;
    MarketState boundMarket;
    bool subscribed;

    public event Action<string> OnQuestActivated;
    public event Action<string> OnQuestProgressChanged;
    public event Action<string> OnQuestCompleted;
    public event Action<string, int> OnQuestRewardClaimed;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (questCatalog != null && questCatalog.Length > 0 && states.Count == 0)
            Initialize(questCatalog);
    }

    void OnEnable() => Subscribe();
    void OnDisable() => Unsubscribe();

    public void Initialize(QuestData[] quests)
    {
        questCatalog = quests ?? new QuestData[0];
        states.Clear();
        orderedIds.Clear();
        unlockedLabels.Clear();

        foreach (var q in questCatalog)
        {
            if (q == null || string.IsNullOrEmpty(q.questId) || states.ContainsKey(q.questId)) continue;
            states[q.questId] = new QuestRuntimeState(q);
            orderedIds.Add(q.questId);
        }

        RefreshAvailability();
        Subscribe();
    }

    void Subscribe()
    {
        if (subscribed) return;
        subscribed = true;
        GameplayEvents.OnBuildingPlaced += HandleBuildingPlaced;
        GameplayEvents.OnMarketOpened += HandleMarketOpened;
        GameplayEvents.OnMarketClosed += HandleMarketClosed;
        GameplayEvents.OnItemProduced += HandleItemProduced;
        GameplayEvents.OnVisitorServed += HandleVisitorServed;
        GameplayEvents.OnStallUpgraded += HandleStallUpgraded;
        GameplayEvents.OnEnergyMilestoneReached += HandleEnergyMilestone;
        GameplayEvents.OnAppealChanged += HandleAppealChanged;
        GameplayEvents.OnMarketLevelChanged += HandleMarketLevelChanged;
        GameplayEvents.OnAreaExpanded += HandleAreaExpanded;
        GameplayEvents.OnSpiritInteracted += HandleSpiritInteracted;
    }

    void Unsubscribe()
    {
        if (!subscribed) return;
        subscribed = false;
        GameplayEvents.OnBuildingPlaced -= HandleBuildingPlaced;
        GameplayEvents.OnMarketOpened -= HandleMarketOpened;
        GameplayEvents.OnMarketClosed -= HandleMarketClosed;
        GameplayEvents.OnItemProduced -= HandleItemProduced;
        GameplayEvents.OnVisitorServed -= HandleVisitorServed;
        GameplayEvents.OnStallUpgraded -= HandleStallUpgraded;
        GameplayEvents.OnEnergyMilestoneReached -= HandleEnergyMilestone;
        GameplayEvents.OnAppealChanged -= HandleAppealChanged;
        GameplayEvents.OnMarketLevelChanged -= HandleMarketLevelChanged;
        GameplayEvents.OnAreaExpanded -= HandleAreaExpanded;
        GameplayEvents.OnSpiritInteracted -= HandleSpiritInteracted;
    }

    public QuestRuntimeState GetState(string questId)
    {
        if (string.IsNullOrEmpty(questId)) return null;
        states.TryGetValue(questId, out var st);
        return st;
    }

    public List<QuestRuntimeState> GetActiveQuests()
    {
        var list = new List<QuestRuntimeState>();
        foreach (var id in orderedIds)
            if (states[id].status == QuestStatus.Active || states[id].status == QuestStatus.ReadyToClaim)
                list.Add(states[id]);
        return list;
    }

    public List<QuestRuntimeState> GetAllStates()
    {
        var list = new List<QuestRuntimeState>();
        foreach (var id in orderedIds) list.Add(states[id]);
        return list;
    }

    public bool IsCatalogUnlockedByQuest(string label)
        => !string.IsNullOrEmpty(label) && unlockedLabels.Contains(label);

    public bool IsCatalogItemLockedByQuest(string label, out string requiredQuestTitle)
    {
        requiredQuestTitle = null;
        if (string.IsNullOrEmpty(label) || unlockedLabels.Contains(label)) return false;
        foreach (var id in orderedIds)
        {
            var q = states[id].data;
            if (q == null || q.rewardUnlockLabels == null) continue;
            foreach (var u in q.rewardUnlockLabels)
            {
                if (string.Equals(u, label, StringComparison.OrdinalIgnoreCase))
                {
                    requiredQuestTitle = q.title;
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsCompleted(string questId)
        => states.TryGetValue(questId, out var st) && st.status == QuestStatus.Completed;

    public void RefreshAvailability()
    {
        foreach (var id in orderedIds)
        {
            var st = states[id];
            if (st.status != QuestStatus.Locked) continue;
            if (ArePrerequisitesMet(st.data))
                st.status = QuestStatus.Available;
        }
    }

    bool ArePrerequisitesMet(QuestData data)
    {
        if (data == null || data.prerequisiteQuestIds == null) return true;
        foreach (var req in data.prerequisiteQuestIds)
        {
            if (string.IsNullOrEmpty(req)) continue;
            if (!IsCompleted(req)) return false;
        }
        return true;
    }

    public bool StartQuest(string questId)
    {
        if (!states.TryGetValue(questId, out var st)) return false;
        if (st.status != QuestStatus.Available) return false;

        st.status = QuestStatus.Active;
        EvaluateRetroactiveThresholds(st);
        OnQuestActivated?.Invoke(questId);
        CheckQuestCompletion(st);
        return true;
    }

    public void BindSystems(CurrencyManager cm, MarketState ms)
    {
        boundCurrency = cm;
        boundMarket = ms;
    }

    void EvaluateRetroactiveThresholds(QuestRuntimeState st)
    {
        if (st.data == null || st.data.objectives == null) return;
        var ms = boundMarket != null ? boundMarket : (MarketState.Instance != null ? MarketState.Instance : FindFirstObjectByType<MarketState>());
        var cm = boundCurrency != null ? boundCurrency : (CurrencyManager.Instance != null ? CurrencyManager.Instance : FindFirstObjectByType<CurrencyManager>());
        for (int i = 0; i < st.data.objectives.Length; i++)
        {
            var obj = st.data.objectives[i];
            int target = Mathf.Max(1, obj.targetCount);
            switch (obj.type)
            {
                case QuestObjectiveType.ReachAppeal:
                    if (ms != null)
                        st.counts[i] = Mathf.Clamp(ms.TotalAppeal, st.counts[i], target);
                    break;
                case QuestObjectiveType.ReachMarketLevel:
                    if (cm != null)
                        st.counts[i] = Mathf.Clamp(cm.MarketLevel, st.counts[i], target);
                    break;
                case QuestObjectiveType.OpenMarket:
                    if (ms != null && ms.IsOpen)
                        st.counts[i] = target;
                    break;
                case QuestObjectiveType.PlaceBuilding:
                    int matching = 0;
                    foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
                    {
                        if (b != null && b.placed && KeyMatches(obj.targetKey, b.buildingId))
                            matching++;
                    }
                    if (matching > 0) st.counts[i] = Mathf.Clamp(matching, st.counts[i], target);
                    break;
            }
        }
    }

    public bool ClaimReward(string questId, CurrencyManager cm = null)
    {
        if (!states.TryGetValue(questId, out var st)) return false;
        if (st.status != QuestStatus.ReadyToClaim || st.rewardClaimed) return false;

        // Mark claimed BEFORE calling Earn() to prevent re-entrancy double-reward.
        st.rewardClaimed = true;
        st.status = QuestStatus.Completed;

        int reward = st.data != null ? Mathf.Max(0, st.data.rewardEnergy) : 0;
        if (st.data != null && st.data.rewardUnlockLabels != null)
        {
            foreach (var lbl in st.data.rewardUnlockLabels)
                if (!string.IsNullOrEmpty(lbl)) unlockedLabels.Add(lbl);
        }
        var currency = cm != null ? cm : CurrencyManager.Instance;
        if (reward > 0 && currency != null)
            currency.Earn(reward);

        RefreshAvailability();
        OnQuestRewardClaimed?.Invoke(questId, reward);
        OnQuestCompleted?.Invoke(questId);
        return true;
    }

    void AdvanceObjectives(QuestObjectiveType type, string key, int delta = 1, int absoluteValue = -1)
    {
        foreach (var id in orderedIds)
        {
            var st = states[id];
            if (st.status != QuestStatus.Active || st.data == null || st.data.objectives == null) continue;

            bool changed = false;
            for (int i = 0; i < st.data.objectives.Length; i++)
            {
                var obj = st.data.objectives[i];
                if (obj.type != type || !KeyMatches(obj.targetKey, key)) continue;

                int target = Mathf.Max(1, obj.targetCount);
                int prev = st.counts[i];
                if (prev >= target) continue;

                st.counts[i] = absoluteValue >= 0
                    ? Mathf.Clamp(absoluteValue, prev, target)
                    : Mathf.Min(target, prev + delta);

                if (st.counts[i] != prev) changed = true;
            }

            if (changed)
            {
                OnQuestProgressChanged?.Invoke(id);
                CheckQuestCompletion(st);
            }
        }
    }

    void CheckQuestCompletion(QuestRuntimeState st)
    {
        if (st.status != QuestStatus.Active || !st.AllObjectivesMet()) return;
        AudioManager.Cue(SfxId.Quest);
        st.status = QuestStatus.ReadyToClaim;
        if (st.data != null && st.data.autoClaimOnComplete)
            ClaimReward(st.data.questId, CurrencyManager.Instance);
        else
            OnQuestCompleted?.Invoke(st.data.questId);
    }

    static bool KeyMatches(string expected, string actual)
    {
        if (string.IsNullOrEmpty(expected)) return true;
        return string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);
    }

    void HandleBuildingPlaced(string id, string kind, bool isProd, string item)
    {
        AdvanceObjectives(QuestObjectiveType.PlaceBuilding, id);
        AdvanceObjectives(QuestObjectiveType.PlaceBuildingKind, kind);
    }

    void HandleMarketOpened() => AdvanceObjectives(QuestObjectiveType.OpenMarket, null);
    void HandleMarketClosed() => AdvanceObjectives(QuestObjectiveType.CloseMarket, null);
    void HandleItemProduced(ItemType t, string itemName, int stock) => AdvanceObjectives(QuestObjectiveType.ProduceItem, itemName);
    void HandleVisitorServed(string itemName, ItemType t, int reward, int totalServed) => AdvanceObjectives(QuestObjectiveType.ServeVisitor, itemName);
    void HandleStallUpgraded(string id, string itemName, int newLevel) => AdvanceObjectives(QuestObjectiveType.UpgradeStall, itemName);
    void HandleEnergyMilestone(int milestone, int cur, int target) => AdvanceObjectives(QuestObjectiveType.ReachEnergyMilestone, null, 1, milestone);
    void HandleAppealChanged(int prev, int next) => AdvanceObjectives(QuestObjectiveType.ReachAppeal, null, 0, next);
    void HandleMarketLevelChanged(int prev, int next) => AdvanceObjectives(QuestObjectiveType.ReachMarketLevel, null, 0, next);
    void HandleAreaExpanded(int w, int h) => AdvanceObjectives(QuestObjectiveType.ExpandArea, null);
    void HandleSpiritInteracted(string spiritKind) => AdvanceObjectives(QuestObjectiveType.InteractSpirit, spiritKind);

    public QuestSaveSnapshot ExportState()
    {
        var snap = new QuestSaveSnapshot();
        foreach (var id in orderedIds)
        {
            var st = states[id];
            snap.entries.Add(new SavedQuestEntry
            {
                questId = id,
                status = (int)st.status,
                rewardClaimed = st.rewardClaimed,
                objectiveCounts = (int[])st.counts.Clone()
            });
        }
        foreach (var lbl in unlockedLabels) snap.unlockedCatalogLabels.Add(lbl);
        return snap;
    }

    public void ImportState(QuestSaveSnapshot snap)
    {
        if (snap == null) return;
        unlockedLabels.Clear();
        if (snap.unlockedCatalogLabels != null)
            foreach (var lbl in snap.unlockedCatalogLabels)
                if (!string.IsNullOrEmpty(lbl)) unlockedLabels.Add(lbl);

        if (snap.entries != null)
        {
            foreach (var entry in snap.entries)
            {
                if (entry == null || !states.TryGetValue(entry.questId, out var st)) continue;
                st.status = (QuestStatus)Mathf.Clamp(entry.status, 0, (int)QuestStatus.Completed);
                st.rewardClaimed = entry.rewardClaimed;
                if (entry.objectiveCounts != null)
                {
                    int n = Mathf.Min(st.counts.Length, entry.objectiveCounts.Length);
                    for (int i = 0; i < n; i++) st.counts[i] = Mathf.Max(0, entry.objectiveCounts[i]);
                }
            }
        }
        RefreshAvailability();
    }
}
