using System;
using System.Collections.Generic;

[Serializable]
public class SavedQuestEntry
{
    public string questId;
    public int status;
    public bool rewardClaimed;
    public int[] objectiveCounts;
}

[Serializable]
public class QuestSaveSnapshot
{
    public List<SavedQuestEntry> entries = new List<SavedQuestEntry>();
    public List<string> unlockedCatalogLabels = new List<string>();
}

[Serializable]
public class StorySaveSnapshot
{
    public string currentChapterId;
    public List<string> completedChapterIds = new List<string>();
    public List<string> completedMilestones = new List<string>();
    public List<string> readChapterIds = new List<string>();
}
