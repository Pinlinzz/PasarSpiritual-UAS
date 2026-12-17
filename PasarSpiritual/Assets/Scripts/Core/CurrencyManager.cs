using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    public int startEnergy = 40;
    public int winEnergy = 100;
    public int Coins { get; private set; }

    public int startWood = 20;
    public int startStone = 15;
    public int Wood { get; private set; }
    public int Stone { get; private set; }
    public int WarehouseBonus { get; private set; }

    public int startReputation = 100;
    public int Reputation { get; private set; }
    public int milestone { get; private set; } = 1;
    public int Served { get; set; }
    public int MarketLevel { get; private set; } = 1;
    public int MarketXp { get; private set; }
    public int XpToNextLevel => 50 * MarketLevel;

    public bool Won { get; private set; }
    public bool CampaignWon { get; private set; }
    public bool Lost { get; private set; }

    public const string SpringId = "Telaga Roh";
    public const int SpringPower = 4;
    int springs;
    public const float Capacity = 100f;
    public float Energy { get; private set; } = Capacity;
    public int Generators { get; private set; }
    public int Demand { get; private set; }
    public int Supply => 2 + (Generators + springs) * SpringPower;
    public float NetPower => (Supply - Demand) * .25f;
    float rescan;

    public struct ExpansionRequirement
    {
        public int tier;
        public int energy;
        public int wood;
        public int stone;
        public int minLevel;
        public int minAppeal;
    }

    static readonly ExpansionRequirement[] ExpansionTiers =
    {
        new ExpansionRequirement { tier = 1, energy = 60,  wood = 10, stone = 8,  minLevel = 1, minAppeal = 0  },
        new ExpansionRequirement { tier = 2, energy = 95,  wood = 15, stone = 12, minLevel = 2, minAppeal = 15 },
        new ExpansionRequirement { tier = 3, energy = 135, wood = 20, stone = 18, minLevel = 3, minAppeal = 35 },
        new ExpansionRequirement { tier = 4, energy = 175, wood = 25, stone = 22, minLevel = 4, minAppeal = 60 },
        new ExpansionRequirement { tier = 5, energy = 210, wood = 28, stone = 28, minLevel = 5, minAppeal = 90 }
    };

    public int ExpansionTier
    {
        get
        {
            var gm = GridManager.Instance;
            return gm != null ? Mathf.Clamp((gm.gridWidth - 10) / 2, 0, ExpansionTiers.Length) : 0;
        }
    }

    public int WoodCapacity => 60 + 20 * ExpansionTier + WarehouseBonus;
    public int StoneCapacity => 60 + 20 * ExpansionTier + WarehouseBonus;

    public static ExpansionRequirement GetExpansionRequirementForTier(int tierIndexZeroBased)
        => ExpansionTiers[Mathf.Clamp(tierIndexZeroBased, 0, ExpansionTiers.Length - 1)];

    public bool TryGetNextExpansionRequirement(out ExpansionRequirement req)
    {
        int t = ExpansionTier;
        if (t >= ExpansionTiers.Length)
        {
            req = default;
            return false;
        }
        req = ExpansionTiers[t];
        return true;
    }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        InitForTest();
    }

    public void InitForTest()
    {
        Instance = this;
        Energy = Capacity;
        Generators = springs = Demand = 0;
        Coins = startEnergy;
        Wood = Mathf.Clamp(startWood, 0, WoodCapacity);
        Stone = Mathf.Clamp(startStone, 0, StoneCapacity);
        Reputation = startReputation;
        Won = false;
        CampaignWon = false;
        Lost = false;
    }

    public void RecalculateWarehouseBonus()
    {
        int bonus = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            if (b.buildingId.Contains("Hut")) bonus += 15;
            else if (b.buildingId.Contains("Rumah Joglo")) bonus += 25;
        }
        WarehouseBonus = bonus;
        Wood = Mathf.Min(Wood, WoodCapacity);
        Stone = Mathf.Min(Stone, StoneCapacity);
    }

    public bool CanAfford(int cost) => Coins >= cost;

    public bool CanAfford(int energyCost, int woodCost, int stoneCost)
        => Coins >= energyCost && Wood >= woodCost && Stone >= stoneCost;

    public int AddWood(int amount)
    {
        if (amount <= 0) return 0;
        int before = Wood;
        Wood = Mathf.Clamp(Wood + amount, 0, WoodCapacity);
        int added = Wood - before;
        if (added > 0) GameplayEvents.EmitResourcesChanged(Coins, Wood, Stone);
        return added;
    }

    public int AddStone(int amount)
    {
        if (amount <= 0) return 0;
        int before = Stone;
        Stone = Mathf.Clamp(Stone + amount, 0, StoneCapacity);
        int added = Stone - before;
        if (added > 0) GameplayEvents.EmitResourcesChanged(Coins, Wood, Stone);
        return added;
    }

    public bool SpendResources(int energyCost, int woodCost, int stoneCost)
    {
        if (!CanAfford(energyCost, woodCost, stoneCost)) return false;
        Coins -= Mathf.Max(0, energyCost);
        Wood -= Mathf.Max(0, woodCost);
        Stone -= Mathf.Max(0, stoneCost);
        GameplayEvents.EmitResourcesChanged(Coins, Wood, Stone);
        return true;
    }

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
        // target naik tiap sesi, tapi tidak boleh di bawah koin yang sudah dibawa
        winEnergy = Mathf.Max(TargetEnergy(), Coins + 100);
        Debug.Log("[Milestone] target berikutnya " + winEnergy);
    }

    public int TargetEnergy()
    {
        return TargetFor(milestone);
    }

    // target sesi berikutnya, buat teks "Target berikutnya ..." di layar menang
    public int NextTarget() => Mathf.Max(TargetFor(milestone + 1), Coins + 100);

    static int TargetFor(int m)
    {
        int[] targets = { 100, 200, 350, 550 };
        return targets[Mathf.Clamp(m - 1, 0, targets.Length - 1)];
    }

    public bool Spend(int cost)
    {
        if (Coins < cost) return false;
        Coins -= cost;
        GameplayEvents.EmitResourcesChanged(Coins, Wood, Stone);
        return true;
    }

    void Update()
    {
        if (!GameSession.Instance || !GameSession.Instance.Started || HudUI.Paused || Lost || Won || CampaignWon) return;
        if (!TutorialManager.IsTutorialActive && TutorialOverrideProfile.Active?.IsTutorialScene != true)
        {
            rescan -= Time.deltaTime;
            if (rescan <= 0) { rescan = .5f; RefreshDemand(); }
            TickPower(Time.deltaTime);
        }
        EvaluateCampaignVictory();
    }

    public void RefreshDemand()
    {
        // Only legacy purchases are serialized in Generators. Placed springs
        // are already persisted in the building list.
        springs = Demand = 0;
        foreach (var building in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (!building.placed || building.isWalkablePath) continue;
            if (building.buildingId == SpringId)
            {
                springs++;
                continue;
            }
            Demand += building is ProductionBuilding ? 2 : 1;
        }
    }

    public void RestorePower(float reserve, int generators)
    {
        Generators = Mathf.Max(0, generators);
        Energy = Mathf.Clamp(reserve, 0, Capacity);
        RefreshDemand();
        TickPower(0);
    }

    public void TickPower(float seconds)
    {
        if (Lost || Won || CampaignWon) return;
        bool aboveWarning = Energy > Capacity * .2f;
        Energy = Mathf.Clamp(Energy + NetPower * Mathf.Max(0, seconds), 0, Capacity);
        if (aboveWarning && Energy > 0 && Energy <= Capacity * .2f) AudioManager.Cue(SfxId.Warning);
        if (Energy <= 0) Lost = true;
    }

    public void EvaluateCampaignVictory()
    {
        if (CampaignWon || Lost) return;
        var gm = GridManager.Instance;
        var qm = QuestManager.Instance;
        if (gm == null || qm == null) return;
        if (gm.FullyExpanded && qm.IsCompleted("q_ch5_1"))
            TriggerCampaignVictory();
    }

    public void TriggerCampaignVictory()
    {
        if (CampaignWon || Lost) return;
        CampaignWon = true;
        Debug.Log("CAMPAIGN WIN! Kabut kelupaan sirna dan Lentera Abadi menyala!");
        GameplayEvents.EmitCampaignWon();
    }

    public void Earn(int amount)
    {
        if (Lost) return;
        Coins += amount;
        AddXp(Mathf.Max(5, amount));
        GameplayEvents.EmitResourcesChanged(Coins, Wood, Stone);
        if (!Won && Coins >= winEnergy)
        {
            Won = true;
            Debug.Log($"WIN! Koin mencapai {Coins}");
            GameplayEvents.EmitEnergyMilestoneReached(milestone, Coins, winEnergy);
        }
    }

    public void AddXp(int amount)
    {
        if (amount <= 0) return;
        int prevLevel = MarketLevel;
        MarketXp += amount;
        while (MarketXp >= XpToNextLevel)
        {
            MarketXp -= XpToNextLevel;
            MarketLevel++;
            Debug.Log($"[MarketLevel] Naik ke Lv {MarketLevel}!");
        }
        if (MarketLevel > prevLevel)
            GameplayEvents.EmitMarketLevelChanged(prevLevel, MarketLevel);
    }

    public void LoadState(int energy, int reputation, int loadedMilestone, int served, int marketLevel = 1, int marketXp = 0, int wood = 20, int stone = 15)
    {
        Coins = Mathf.Max(0, energy);
        Reputation = Mathf.Clamp(reputation, 0, 100);
        milestone = Mathf.Max(1, loadedMilestone);
        Served = Mathf.Max(0, served);
        MarketLevel = Mathf.Max(1, marketLevel);
        MarketXp = Mathf.Max(0, marketXp);
        RecalculateWarehouseBonus();
        Wood = Mathf.Clamp(wood, 0, WoodCapacity);
        Stone = Mathf.Clamp(stone, 0, StoneCapacity);
        Won = false;
        CampaignWon = false;
        Lost = false;
        winEnergy = Mathf.Max(TargetEnergy(), Coins + 100);
    }
}
