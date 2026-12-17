using UnityEngine;

public enum BuildingCategory
{
    Esensial,
    Dekorasi,
    JalanLampu
}

public class Building : MonoBehaviour
{
    public string buildingId;
    public BuildingCategory category = BuildingCategory.Esensial;
    public int sizeX = 1;
    public int sizeY = 1;
    public int cost = 10;
    public int woodCost;
    public int stoneCost;
    public bool placed;   // dibangun player → boleh dipindah / dijual

    [Header("Oboro Appeal & Path")]
    public int appealBonus;
    public int appealRadius = 3;
    public bool isWalkablePath;
    public bool allowOnPath;

    [Header("Durability (Task 6C)")]
    public const int MaxHp = 100;
    public int hp = MaxHp;

    public bool IsDamaged => hp < MaxHp;

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        hp = Mathf.Clamp(hp - amount, 0, MaxHp);
    }

    public void Repair(int amount)
    {
        if (amount <= 0) return;
        hp = Mathf.Clamp(hp + amount, 0, MaxHp);
    }

    public void GetRepairCost(out int woodCost, out int stoneCost)
    {
        if (hp >= MaxHp) { woodCost = 0; stoneCost = 0; return; }
        int missing = MaxHp - hp;
        woodCost = Mathf.Max(1, Mathf.CeilToInt(missing / 30f));
        stoneCost = Mathf.Max(1, Mathf.CeilToInt(missing / 35f));
    }

    public bool TryRepair(CurrencyManager cm)
    {
        if (!IsDamaged || cm == null) return false;
        GetRepairCost(out int w, out int s);
        if (!cm.SpendResources(0, w, s)) return false;
        hp = MaxHp;
        return true;
    }
}
