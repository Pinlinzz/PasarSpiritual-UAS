using System;

/// <summary>
/// Decoupled static gameplay event channel for StoryManager and QuestManager (Phase 5B).
/// Core systems emit events without depending on story/quest logic.
/// </summary>
public static class GameplayEvents
{
    public static event Action<string, string, bool, string> OnBuildingPlaced;
    public static event Action OnMarketOpened;
    public static event Action OnMarketClosed;
    public static event Action<string, ItemType, int, int> OnVisitorServed;
    public static event Action<int, int, int> OnEnergyMilestoneReached;
    public static event Action<int, int> OnAreaExpanded;
    public static event Action<ItemType, string, int> OnItemProduced;
    public static event Action<string, string, int> OnStallUpgraded;
    public static event Action<int, int> OnAppealChanged;
    public static event Action<int, int> OnMarketLevelChanged;
    public static event Action<string> OnSpiritInteracted;
    public static event Action<int, int, int> OnResourcesChanged;
    public static event Action OnCampaignWon;
    public static event Action<string, string, int, int> OnVillageTraded;

    public static void EmitBuildingPlaced(string buildingId, string kind, bool isProduction, string itemName)
        => OnBuildingPlaced?.Invoke(buildingId, kind, isProduction, itemName);

    public static void EmitMarketOpened() => OnMarketOpened?.Invoke();
    public static void EmitMarketClosed() => OnMarketClosed?.Invoke();

    public static void EmitVisitorServed(string itemName, ItemType itemType, int reward, int totalServed)
        => OnVisitorServed?.Invoke(itemName, itemType, reward, totalServed);

    public static void EmitEnergyMilestoneReached(int milestone, int currentEnergy, int targetEnergy)
        => OnEnergyMilestoneReached?.Invoke(milestone, currentEnergy, targetEnergy);

    public static void EmitAreaExpanded(int newWidth, int newHeight)
        => OnAreaExpanded?.Invoke(newWidth, newHeight);

    public static void EmitItemProduced(ItemType itemType, string itemName, int newStock)
        => OnItemProduced?.Invoke(itemType, itemName, newStock);

    public static void EmitStallUpgraded(string buildingId, string itemName, int newLevel)
        => OnStallUpgraded?.Invoke(buildingId, itemName, newLevel);

    public static void EmitAppealChanged(int previousAppeal, int newAppeal)
        => OnAppealChanged?.Invoke(previousAppeal, newAppeal);

    public static void EmitMarketLevelChanged(int previousLevel, int newLevel)
        => OnMarketLevelChanged?.Invoke(previousLevel, newLevel);

    public static void EmitSpiritInteracted(string spiritKind)
        => OnSpiritInteracted?.Invoke(spiritKind);

    public static void EmitResourcesChanged(int energy, int wood, int stone)
        => OnResourcesChanged?.Invoke(energy, wood, stone);

    public static void EmitCampaignWon() => OnCampaignWon?.Invoke();

    public static void EmitVillageTraded(string villageName, string resourceName, int amount, int energyDelta)
        => OnVillageTraded?.Invoke(villageName, resourceName, amount, energyDelta);

    public static void ClearAll()
    {
        OnBuildingPlaced = null;
        OnMarketOpened = null;
        OnMarketClosed = null;
        OnVisitorServed = null;
        OnEnergyMilestoneReached = null;
        OnAreaExpanded = null;
        OnItemProduced = null;
        OnStallUpgraded = null;
        OnAppealChanged = null;
        OnMarketLevelChanged = null;
        OnSpiritInteracted = null;
        OnResourcesChanged = null;
        OnCampaignWon = null;
        OnVillageTraded = null;
    }
}
