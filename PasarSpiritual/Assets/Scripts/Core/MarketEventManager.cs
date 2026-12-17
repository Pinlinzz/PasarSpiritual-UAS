using System;
using System.Collections.Generic;
using UnityEngine;

public enum MarketEventType
{
    PajakRoh,
    BanditHutan,
    KebakaranPasar,
    HujanLembah,
    FestivalBulan,
    BerkahLeluhur
}

/// <summary>
/// Manages the 6 sudden market events, building HP damage/counterplay,
/// and progressive difficulty scaling by MarketLevel (Tasks 6C & 6D).
/// </summary>
public class MarketEventManager : MonoBehaviour
{
    public static MarketEventManager Instance { get; private set; }

    public string LastEventTitle { get; private set; } = "";
    public string LastEventMessage { get; private set; } = "";
    public float BannerTimer { get; private set; }
    public float FestivalTimer { get; private set; }
    public float RainTimer { get; private set; }
    public float NextEventTimer { get; private set; } = 75f;

    public bool IsFestivalActive => FestivalTimer > 0f;
    public bool IsRainActive => RainTimer > 0f;

    public event Action<MarketEventType, string, string> OnEventTriggered;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        NextEventTimer = 75f;
    }

    void Update()
    {
        if (TutorialOverrideProfile.Active != null && TutorialOverrideProfile.Active.DisableRandomEvents) return;
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (HudUI.Paused) return;
        var cm = CurrencyManager.Instance;
        if (cm != null && (cm.Lost || cm.CampaignWon)) return;

        float dt = Time.deltaTime;
        if (BannerTimer > 0f) BannerTimer = Mathf.Max(0f, BannerTimer - dt);
        if (FestivalTimer > 0f) FestivalTimer = Mathf.Max(0f, FestivalTimer - dt);
        if (RainTimer > 0f) RainTimer = Mathf.Max(0f, RainTimer - dt);

        NextEventTimer -= dt;
        if (NextEventTimer <= 0f)
        {
            int lv = cm != null ? cm.MarketLevel : 1;
            NextEventTimer = GetEffectiveEventInterval(lv);
            TriggerEvent(PickEventForLevel(lv));
        }
    }

    public static float GetEffectiveEventInterval(int marketLevel)
        => Mathf.Max(45f, 95f - Mathf.Max(0, marketLevel - 1) * 7f);

    public static int GetProgressiveMaxConcurrentBonus(int marketLevel)
        => Mathf.Clamp((marketLevel - 1) / 2, 0, 4);

    public static float GetProgressiveSpawnIntervalReduction(int marketLevel)
        => Mathf.Min(3.2f, Mathf.Max(0, marketLevel - 1) * 0.45f);

    public static MarketEventType PickEventForLevel(int marketLevel)
    {
        float r = UnityEngine.Random.value;
        if (marketLevel < 3)
        {
            if (r < 0.28f) return MarketEventType.PajakRoh;
            if (r < 0.54f) return MarketEventType.HujanLembah;
            if (r < 0.78f) return MarketEventType.FestivalBulan;
            return MarketEventType.BerkahLeluhur;
        }

        if (r < 0.18f) return MarketEventType.PajakRoh;
        if (r < 0.38f) return MarketEventType.BanditHutan;
        if (r < 0.58f) return MarketEventType.KebakaranPasar;
        if (r < 0.72f) return MarketEventType.HujanLembah;
        if (r < 0.86f) return MarketEventType.FestivalBulan;
        return MarketEventType.BerkahLeluhur;
    }

    public void TriggerEvent(MarketEventType type)
    {
        var cm = CurrencyManager.Instance;
        int lv = cm != null ? cm.MarketLevel : 1;
        string title;
        string msg;

        switch (type)
        {
            case MarketEventType.PajakRoh:
            {
                title = "Pajak Roh Lembah";
                int tax = 8 + lv * 2;
                if (cm != null)
                {
                    int paid = Mathf.Min(cm.Energy, tax);
                    if (paid > 0) cm.Spend(paid);
                    msg = $"Penjaga lembah menagih {paid} Energi spiritual.";
                }
                else msg = $"Tagihan {tax} Energi.";
                break;
            }
            case MarketEventType.BanditHutan:
            {
                title = "Bandit Hutan!";
                var targets = CollectPlacedBuildings();
                if (targets.Count == 0)
                {
                    msg = "Bandit melintas, namun pasar masih kosong.";
                    break;
                }
                var b = targets[UnityEngine.Random.Range(0, targets.Count)];
                if (BuildingEffects.IsProtectedFromBandit(b.transform.position))
                {
                    msg = $"Menara Kentongan menggagalkan bandit di dekat {b.buildingId}!";
                }
                else
                {
                    int steal = 5 + lv * 2;
                    if (cm != null) cm.Spend(Mathf.Min(cm.Energy, steal));
                    b.TakeDamage(20);
                    msg = $"Bandit menjarah {steal} Energi & merusak {b.buildingId} (HP {b.hp}/100).";
                }
                break;
            }
            case MarketEventType.KebakaranPasar:
            {
                title = "Kebakaran Pasar!";
                var targets = CollectPlacedBuildings();
                if (targets.Count == 0)
                {
                    msg = "Percikan api padam sebelum mengenai bangunan.";
                    break;
                }
                int count = Mathf.Min(targets.Count, 1 + lv / 3);
                int damaged = 0, blocked = 0, destroyed = 0;
                int dmg = 30 + lv * 5;
                for (int i = 0; i < count; i++)
                {
                    var b = targets[i];
                    if (b == null) continue;
                    if (BuildingEffects.IsProtectedFromFire(b.transform.position))
                    {
                        blocked++;
                        continue;
                    }
                    b.TakeDamage(dmg);
                    damaged++;
                    if (b.hp <= 0)
                    {
                        destroyed++;
                        b.placed = false;
                        if (GridManager.Instance != null) GridManager.Instance.RemoveBuilding(b);
                        if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.OnBuildingRemoved(b);
                        Destroy(b.gameObject);
                    }
                }
                if (cm != null && destroyed > 0) cm.RecalculateWarehouseBonus();
                if (MarketState.Instance != null && destroyed > 0) MarketState.Instance.RecalculateTotalAppeal();
                msg = damaged == 0
                    ? $"Sumur & Kolam Air memadamkan {blocked} titik api!"
                    : $"{damaged} bangunan terbakar ({destroyed} hancur), {blocked} terlindungi air.";
                break;
            }
            case MarketEventType.HujanLembah:
            {
                title = "Hujan Lembah";
                RainTimer = 20f;
                if (cm != null)
                {
                    cm.Earn(8);
                    cm.AddWood(4);
                }
                msg = "Hujan menyegarkan lembah (+8 Energi, +4 Kayu, bebas api 20d).";
                break;
            }
            case MarketEventType.FestivalBulan:
            {
                title = "Festival Bulan";
                FestivalTimer = 25f;
                if (cm != null) cm.Earn(10);
                msg = "Pengunjung membludak! +3 kapasitas tamu & +25% bonus transaksi selama 25d.";
                break;
            }
            default:
            {
                title = "Berkah Leluhur";
                int repaired = 0;
                foreach (var b in CollectPlacedBuildings())
                {
                    if (b.IsDamaged) { b.Repair(15); repaired++; }
                }
                if (cm != null)
                {
                    cm.AddReputation(10);
                    cm.Earn(12);
                }
                msg = $"Leluhur memberkati pasar (+12 Energi, +10 Reputasi, {repaired} bangunan pulih).";
                break;
            }
        }

        LastEventTitle = title;
        LastEventMessage = msg;
        BannerTimer = 8f;
        Debug.Log($"[MarketEvent] {title}: {msg}");
        OnEventTriggered?.Invoke(type, title, msg);
    }

    static List<Building> CollectPlacedBuildings()
    {
        var list = new List<Building>();
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
            if (b != null && b.placed) list.Add(b);
        return list;
    }
}
