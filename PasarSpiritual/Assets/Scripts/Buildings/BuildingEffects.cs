using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Provides tactical gameplay effects and descriptions for all 29 catalog buildings (Task A3).
/// </summary>
public class BuildingEffects : MonoBehaviour
{
    public static BuildingEffects Instance { get; private set; }

    float natureTimer;
    float restTimer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (HudUI.Paused) return;
        TickPassiveEffects(Time.deltaTime);
    }

    public void TickPassiveEffects(float dt)
    {
        var cm = CurrencyManager.Instance;
        if (cm == null || cm.Lost) return;

        natureTimer += dt;
        if (natureTimer >= 30f)
        {
            natureTimer = 0f;
            int natureCount = 0;
            int woodProducerCount = 0;
            foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
            {
                if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
                if (IsNatureBuilding(b.buildingId)) natureCount++;
                if (b.buildingId.Contains("Bambu") || b.buildingId.Contains("Pohon")) woodProducerCount++;
            }
            int energyGain = Mathf.Min(3, natureCount / 3);
            int woodGain = Mathf.Min(2, woodProducerCount / 2);
            if (energyGain > 0) cm.Earn(energyGain);
            if (woodGain > 0) cm.AddWood(woodGain);
        }

        restTimer += dt;
        if (restTimer >= 45f)
        {
            restTimer = 0f;
            int restCount = 0;
            foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
            {
                if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
                if (b.buildingId.Contains("Bangku") || b.buildingId.Contains("Gazebo")) restCount++;
            }
            if (restCount > 0 && cm.Reputation < 100)
                cm.AddReputation(Mathf.Min(2, Mathf.Max(1, restCount / 2)));
        }
    }

    public static bool IsNatureBuilding(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        return id.Contains("Rumput") || id.Contains("Semak") || id.Contains("Batu Lembah") ||
               id.Contains("Bambu") || id.Contains("Pohon");
    }

    public static int GetExtraVisitorCapacity()
    {
        int bonus = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            if (b.buildingId.Contains("Pendopo Agung") || b.buildingId.Contains("Pendopo Leluhur")) bonus += 2;
            else if (b.buildingId.Contains("Pendopo") || b.buildingId.Contains("Menara") || b.buildingId.Contains("Gerbang Suci")) bonus += 1;
        }
        return Mathf.Clamp(bonus, 0, 8);
    }

    public static float GetVisitorSpeedMultiplier()
    {
        int signs = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b != null && b.placed && !string.IsNullOrEmpty(b.buildingId) && b.buildingId.Contains("Papan Petunjuk"))
                signs++;
        }
        return 1f + Mathf.Min(0.30f, signs * 0.10f);
    }

    public static float GetProductionSpeedMultiplier(Vector3 stallPos)
    {
        float bonus = 0f;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            float dist = Vector3.Distance(stallPos, b.transform.position);
            if ((b.buildingId.Contains("Sumur") || b.buildingId.Contains("Kolam")) && dist <= 6f) bonus += 0.10f;
            else if (b.buildingId.Contains("Rumah Joglo") && dist <= 8f) bonus += 0.10f;
            else if (b.buildingId.Contains("Cart") && dist <= 6f) bonus += 0.08f;
        }
        return 1f + Mathf.Min(0.45f, bonus);
    }

    public static int GetNightLanternAppealBonus()
    {
        var tod = TimeOfDayController.Instance;
        if (tod == null) return 0;
        bool eveningOrNight = tod.CurrentPhase == DayPhase.Senja || tod.CurrentPhase == DayPhase.Malam;
        if (!eveningOrNight) return 0;

        int bonus = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            if (b.buildingId.Contains("Lampu Jalan")) bonus += 3;
            else if (b.buildingId.Contains("Lampion") || b.buildingId.Contains("Floating Lantern")) bonus += 5;
            else if (b.buildingId.Contains("Pendopo")) bonus += 6;
        }
        return bonus;
    }

    public static bool IsProtectedFromFire(Vector3 pos)
    {
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            float dist = Vector3.Distance(pos, b.transform.position);
            if (b.buildingId.Contains("Kolam") && dist <= 8f) return true;
            if (b.buildingId.Contains("Sumur") && dist <= 6f) return true;
            if (b.buildingId.Contains("Water Canal") && dist <= 5f) return true;
        }
        return false;
    }

    public static bool IsProtectedFromBandit(Vector3 pos)
    {
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            if (b.buildingId.Contains("Menara Kentongan") && Vector3.Distance(pos, b.transform.position) <= 10f)
                return true;
        }
        return false;
    }

    public static string GetEffectTag(string label)
    {
        if (string.IsNullOrEmpty(label)) return "";
        if (label.Contains("Stand Sesaji")) return "Produksi Sesaji Bunga";
        if (label.Contains("Warung Dupa")) return "Produksi Dupa";
        if (label.Contains("Warung kerajinan")) return "Produksi Kain Batik";
        if (label.Contains("Monumen Teleport")) return "Gerbang Spawn Roh";
        if (label.Contains("Gerbang Suci")) return "Gerbang ke-2 · +1 Tamu";
        if (label.Contains("Pendopo Agung")) return "+20 Appeal · +2 Tamu";
        if (label.Contains("Pendopo Leluhur")) return "+22 Appeal · +2 Tamu";
        if (label.Contains("Pendopo")) return "+15 Appeal · +1 Tamu";
        if (label.Contains("Sumur")) return "Anti-Bakar 6m · +10% Prod";
        if (label.Contains("Kolam Air")) return "Anti-Bakar 8m · +10% Prod";
        if (label.Contains("Water Canal")) return "Anti-Bakar 5m · Air";
        if (label.Contains("Menara Kentongan")) return "Anti-Bandit 10m · +1 Tamu";
        if (label.Contains("Hut")) return "+15 Kapasitas Gudang";
        if (label.Contains("Rumah Joglo")) return "+25 Gudang · +10% Prod";
        if (label.Contains("Cart")) return "+8% Kecepatan Prod";
        if (label.Contains("Bangku Roh")) return "+5 Appeal · Pulih Reputasi";
        if (label.Contains("Gazebo")) return "+12 Appeal · Pulih Reputasi";
        if (label.Contains("Papan Petunjuk")) return "+10% Gerak Pengunjung";
        if (label.Contains("Lampu Jalan")) return "Cahaya Malam · +3 Appeal";
        if (label.Contains("Lampion Gantung")) return "Cahaya Malam · +5 Appeal";
        if (label.Contains("Floating Lantern")) return "Cahaya Malam · +5 Appeal";
        if (label.Contains("Path Batu")) return "Jalan +35% Kecepatan";
        if (label.Contains("Wooden Bridge") || label.Contains("Jembatan Kayu")) return "Jembatan · +35% Kecepatan";
        if (label.Contains("Rumpun Bambu") || label.Contains("Pohon Lembah")) return "Alam · Regen Energi & Kayu";
        if (IsNatureBuilding(label)) return "Alam · Regen Energi Pasif";
        return "";
    }
}
