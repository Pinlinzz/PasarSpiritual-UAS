using UnityEngine;

[CreateAssetMenu(menuName = "PasarSpiritual/Story/Quest Data", fileName = "QuestData")]
public class QuestData : ScriptableObject
{
    public string questId;
    public string title;
    [TextArea(2, 4)] public string description;
    public string giverId;
    [TextArea(2, 4)] public string openingDialogue;
    [TextArea(2, 4)] public string completionDialogue;
    public string[] prerequisiteQuestIds = new string[0];
    public QuestObjectiveData[] objectives = new QuestObjectiveData[0];
    public int rewardEnergy = 15;
    public string[] rewardUnlockLabels = new string[0];
    public string rewardSummary;
    public bool autoClaimOnComplete;
}
