using System;
using System.Collections.Generic;
using UnityEngine;

public class MarketState : MonoBehaviour
{
    public static MarketState Instance { get; private set; }

    public bool IsOpen { get; private set; } = true;
    public float SpeedMultiplier { get; private set; } = 1f;
    public int TotalAppeal { get; private set; }

    public event Action OnStateChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetMarketOpen(bool open)
    {
        if (IsOpen == open) return;
        IsOpen = open;
        OnStateChanged?.Invoke();
        if (open) GameplayEvents.EmitMarketOpened();
        else GameplayEvents.EmitMarketClosed();
    }

    public void ToggleMarket() => SetMarketOpen(!IsOpen);

    public void ToggleSpeed()
    {
        SpeedMultiplier = SpeedMultiplier > 1.5f ? 1f : 2f;
        if (!HudUI.Paused) Time.timeScale = SpeedMultiplier;
        OnStateChanged?.Invoke();
    }

    public bool ShouldApplyMissedSalePenalty() => IsOpen;

    public float CalculateRewardMultiplier(Vector2Int stallCell, IEnumerable<Tuple<Building, Vector2Int>> decorations)
    {
        int bonusPct = 0;
        if (decorations != null)
        {
            foreach (var pair in decorations)
            {
                var b = pair.Item1;
                if (b == null || b.appealBonus <= 0 || b.appealRadius <= 0) continue;
                int dist = Mathf.Abs(stallCell.x - pair.Item2.x) + Mathf.Abs(stallCell.y - pair.Item2.y);
                if (dist <= b.appealRadius) bonusPct += b.appealBonus;
            }
        }
        return 1f + bonusPct / 100f;
    }

    public float RewardMultiplierForCell(Vector2Int stallCell)
    {
        if (GridManager.Instance == null) return 1f;
        var list = new List<Tuple<Building, Vector2Int>>();
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b != null && b.placed && b.appealBonus > 0)
            {
                var c = GridManager.Instance.CellOf(b);
                if (c.x >= 0) list.Add(new Tuple<Building, Vector2Int>(b, c));
            }
        }
        return CalculateRewardMultiplier(stallCell, list);
    }

    public void RecalculateTotalAppeal(bool silent = false)
    {
        int prev = TotalAppeal;
        int sum = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
            if (b != null && b.placed) sum += b.appealBonus;
        sum += BuildingEffects.GetNightLanternAppealBonus();
        TotalAppeal = sum;
        OnStateChanged?.Invoke();
        if (!silent && TotalAppeal != prev)
            GameplayEvents.EmitAppealChanged(prev, TotalAppeal);
    }
}
