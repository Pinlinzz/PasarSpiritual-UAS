using UnityEngine;

public class ProductionBuilding : Building
{
    [Header("Production")]
    public string itemName = "Item";
    public float productionTime = 9f;
    public int maxStack = 2;
    public int rewardMin = 3, rewardMax = 7;   // spirit per transaksi dari aset ini

    int stock;
    float timer;

    public bool HasStock => stock > 0;
    public bool IsFull => stock >= maxStack;

    void Update()
    {
        if (stock >= maxStack) return;
        timer += Time.deltaTime;
        if (timer >= productionTime)
        {
            timer = 0f;
            stock++;
        }
    }

    public bool TryTakeItem()
    {
        if (stock <= 0) return false;
        stock--;
        return true;
    }
}
