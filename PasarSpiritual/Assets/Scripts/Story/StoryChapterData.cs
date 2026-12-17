using UnityEngine;

[CreateAssetMenu(menuName = "PasarSpiritual/Story/Story Chapter Data", fileName = "StoryChapterData")]
public class StoryChapterData : ScriptableObject
{
    public string chapterId;
    public string title;
    [TextArea(2, 4)] public string summary;
    public string prerequisiteChapterId;
    public string[] requiredQuestIds = new string[0];
    public string storyMilestoneId;
    [TextArea(3, 8)] public string[] pages = new string[0];
}
