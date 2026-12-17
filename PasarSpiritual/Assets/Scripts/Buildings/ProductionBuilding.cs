using UnityEngine;

public enum ItemType
{
    Sesaji,
    Batik,
    Dupa
}

public class ProductionBuilding : Building
{
    [Header("Production")]
    public ItemType itemType = ItemType.Sesaji;
    public string itemName = "Item";
    public float productionTime = 9f;
    public int maxStack = 2;
    public int rewardMin = 3, rewardMax = 7;   // spirit per transaksi dari aset ini
    public Transform[] stockVisuals = new Transform[0];

    [Header("Upgrade (Lv 1..3)")]
    public int level = 1;
    public int maxLevel = 3;

    int stock;
    float timer;

    public int Stock => stock;
    public float ProductionTimer => timer;

    public void RestoreProduction(int count, float elapsed)
    {
        stock = Mathf.Clamp(count, 0, maxStack);
        timer = Mathf.Clamp(elapsed, 0, EffectiveProductionTime);
        SyncStockVisuals();
    }
    public bool HasStock => stock > 0;
    public bool IsFull => stock >= maxStack;
    public bool CanUpgrade => level < maxLevel;
    public int UpgradeCost => Mathf.Max(10, cost * level);
    public float RewardMultiplier => 1f + (level - 1) * 0.25f;
    public float EffectiveProductionTime => productionTime * Mathf.Max(0.7f, 1f - (level - 1) * 0.15f);

    void Update()
    {
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (stock >= maxStack) return;
        float todMult = TimeOfDayController.Instance != null ? TimeOfDayController.Instance.GetProductionModifier() : 1f;
        timer += Time.deltaTime * BuildingEffects.GetProductionSpeedMultiplier(transform.position) * todMult;
        if (timer >= EffectiveProductionTime)
        {
            timer = 0f;
            stock++;
            SyncStockVisuals();
            GameplayEvents.EmitItemProduced(itemType, itemName, stock);
        }
    }

    public bool TryTakeItem()
    {
        if (stock <= 0) return false;
        stock--;
        SyncStockVisuals();
        return true;
    }

    public bool TryUpgrade(CurrencyManager cm)
    {
        if (!CanUpgrade || cm == null) return false;
        if (!cm.Spend(UpgradeCost)) return false;
        level++;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxId.Upgrade);
        GameplayEvents.EmitStallUpgraded(buildingId, itemName, level);
        return true;
    }

    void SyncStockVisuals()
    {
        if (stockVisuals == null) return;
        for (int i = 0; i < stockVisuals.Length; i++)
            if (stockVisuals[i] != null) stockVisuals[i].gameObject.SetActive(i < stock);
    }
}
