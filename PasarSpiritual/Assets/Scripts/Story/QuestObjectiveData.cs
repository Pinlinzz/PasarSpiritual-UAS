using System;

public enum QuestObjectiveType
{
    PlaceBuilding,
    PlaceBuildingKind,
    OpenMarket,
    CloseMarket,
    ProduceItem,
    ServeVisitor,
    UpgradeStall,
    ReachEnergyMilestone,
    ReachAppeal,
    ReachMarketLevel,
    ExpandArea,
    InteractSpirit
}

[Serializable]
public class QuestObjectiveData
{
    public string objectiveId;
    public string description;
    public QuestObjectiveType type;
    public string targetKey;
    public int targetCount = 1;
}
