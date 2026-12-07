using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    public int startEnergy = 40;
    public int winEnergy = 100;
    public int Energy { get; private set; }

    public int startReputation = 100;
    public int Reputation { get; private set; }
    public int milestone { get; private set; } = 1;
    public int Served { get; set; }
    public int MarketLevel { get; private set; } = 1;
    public int MarketXp { get; private set; }
    public int XpToNextLevel => 50 * MarketLevel;

    public bool Won { get; private set; }
    public bool Lost { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        Energy = startEnergy;
        Reputation = startReputation;
    }

    public bool CanAfford(int cost) => Energy >= cost;

    public void AddReputation(int delta)
    {
        Reputation = Mathf.Clamp(Reputation + delta, 0, 100);
        if (Reputation <= 0 && !Lost)
        {
            Lost = true;
            Debug.Log("LOSE! Reputasi habis");
        }
    }

    public void NextMilestone()
    {
        milestone++;
        Won = false;
        // target naik tiap sesi, tapi tidak boleh di bawah energi yang sudah dibawa
        winEnergy = Mathf.Max(TargetEnergy(), Energy + 100);
        Debug.Log("[Milestone] target berikutnya " + winEnergy);
    }

    public int TargetEnergy()
    {
        return TargetFor(milestone);
    }

    // target sesi berikutnya, buat teks "Target berikutnya ..." di layar menang
    public int NextTarget() => Mathf.Max(TargetFor(milestone + 1), Energy + 100);

    static int TargetFor(int m)
    {
        int[] targets = { 100, 200, 350, 550 };
        return targets[Mathf.Clamp(m - 1, 0, targets.Length - 1)];
    }

    public bool Spend(int cost)
    {
        if (Energy < cost) return false;
        Energy -= cost;
        CheckLose();
        return true;
    }

    // kalah kalau energi habis dan tidak ada bangunan produksi yang bisa memulihkan
    void CheckLose()
    {
        if (Won || Lost || Energy > 0) return;
        if (FindObjectOfType<ProductionBuilding>() != null) return;
        Lost = true;
        Debug.Log("LOSE! Energi spiritual habis");
    }

    public void Earn(int amount)
    {
        Energy += amount;
        AddXp(Mathf.Max(5, amount));
        if (!Won && Energy >= winEnergy)
        {
            Won = true;
            Debug.Log($"WIN! Energi Spiritual mencapai {Energy}");
        }
    }

    public void AddXp(int amount)
    {
        if (amount <= 0) return;
        MarketXp += amount;
        while (MarketXp >= XpToNextLevel)
        {
            MarketXp -= XpToNextLevel;
            MarketLevel++;
            Debug.Log($"[MarketLevel] Naik ke Lv {MarketLevel}!");
        }
    }

    public void LoadState(int energy, int reputation, int loadedMilestone, int served, int marketLevel = 1, int marketXp = 0)
    {
        Energy = Mathf.Max(0, energy);
        Reputation = Mathf.Clamp(reputation, 0, 100);
        milestone = Mathf.Max(1, loadedMilestone);
        Served = Mathf.Max(0, served);
        MarketLevel = Mathf.Max(1, marketLevel);
        MarketXp = Mathf.Max(0, marketXp);
        Won = false;
        Lost = false;
        winEnergy = Mathf.Max(TargetEnergy(), Energy + 100);
    }
}
