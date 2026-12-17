using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scene-scoped sandbox override profile for Tutorial.unity.
/// Automatically resets all overrides in OnDestroy() so campaign state in GameplayDemo.unity never leaks.
/// </summary>
public class TutorialOverrideProfile : MonoBehaviour
{
    public static TutorialOverrideProfile Active { get; private set; }

    public bool IsTutorialScene { get; private set; }
    public bool AllowTradePreview { get; private set; }
    public bool DisableRandomEvents { get; private set; }
    public bool RestrictPathDragToSingleTile { get; private set; }
    public int MaxTutorialPathsAllowed { get; private set; } = 1;
    public int TutorialExpandEnergyCost { get; private set; } = 15;
    public int TutorialExpandWoodCost { get; private set; } = 4;
    public int TutorialExpandStoneCost { get; private set; } = 4;
    public int TutorialExpandMinAppeal { get; private set; } = 8;

    readonly HashSet<string> allowedBuildingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<Building> protectedFromSell = new HashSet<Building>();
    Building sellTargetOverride;

    public static TutorialOverrideProfile EnsureActive()
    {
        if (Active == null)
        {
            var existing = FindFirstObjectByType<TutorialOverrideProfile>();
            if (existing != null) Active = existing;
            else Active = new GameObject("TutorialOverrideProfile").AddComponent<TutorialOverrideProfile>();
        }
        return Active;
    }

    void Awake()
    {
        if (Active != null && Active != this) { Destroy(gameObject); return; }
        Active = this;
        IsTutorialScene = true;
        DisableRandomEvents = true;
    }

    void OnDestroy()
    {
        ResetAll();
        if (Active == this) Active = null;
    }

    public void EnableSandbox(bool allowTradePreview = true, bool disableRandomEvents = true)
    {
        Active = this;
        IsTutorialScene = true;
        AllowTradePreview = allowTradePreview;
        DisableRandomEvents = disableRandomEvents;
    }

    public void SetAllowedBuildings(params string[] ids)
    {
        allowedBuildingIds.Clear();
        if (ids == null) return;
        foreach (var id in ids)
            if (!string.IsNullOrEmpty(id)) allowedBuildingIds.Add(id);
    }

    public bool IsBuildingAllowed(string id)
    {
        if (!IsTutorialScene || allowedBuildingIds.Count == 0) return true;
        return !string.IsNullOrEmpty(id) && allowedBuildingIds.Contains(id);
    }

    public void SetSellProtection(Building protectedBuilding, Building allowedSellTarget)
    {
        protectedFromSell.Clear();
        if (protectedBuilding != null) protectedFromSell.Add(protectedBuilding);
        sellTargetOverride = allowedSellTarget;
    }

    public void ClearSellProtection()
    {
        protectedFromSell.Clear();
        sellTargetOverride = null;
    }

    public bool CanSellBuilding(Building b)
    {
        if (!IsTutorialScene) return b != null && b.placed;
        if (b == null || !b.placed) return false;
        if (protectedFromSell.Contains(b)) return false;
        if (sellTargetOverride != null && b != sellTargetOverride) return false;
        return true;
    }

    public void SetPathGuard(bool restrictSingleTile, int maxPaths = 1)
    {
        RestrictPathDragToSingleTile = restrictSingleTile;
        MaxTutorialPathsAllowed = Mathf.Max(1, maxPaths);
    }

    public int GetTutorialExpandWoodCost() => IsTutorialScene ? TutorialExpandWoodCost : 6;
    public int GetTutorialExpandStoneCost() => IsTutorialScene ? TutorialExpandStoneCost : 4;
    public int GetTutorialExpandEnergyCost() => IsTutorialScene ? TutorialExpandEnergyCost : 40;
    public int GetTutorialExpandMinAppeal() => IsTutorialScene ? TutorialExpandMinAppeal : 10;

    public void ResetAll()
    {
        IsTutorialScene = false;
        AllowTradePreview = false;
        DisableRandomEvents = false;
        RestrictPathDragToSingleTile = false;
        MaxTutorialPathsAllowed = 1;
        allowedBuildingIds.Clear();
        protectedFromSell.Clear();
        sellTargetOverride = null;
    }
}
