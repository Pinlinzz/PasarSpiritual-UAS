using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SavedBuilding
{
    public string buildingId;
    public int cellX;
    public int cellY;
    public float posX;
    public float posZ;
    public bool hasWorldPos;
    public float yaw;
    public int level = 1;
    public int hp = 100;
    public int stock;
    public float productionTimer;
}

[Serializable]
public class PasarSaveData
{
    public int version = SaveManager.CurrentSchemaVersion;
    public int gridWidth = 10;
    public int gridHeight = 10;
    // Keep the original wallet field for existing saves.
    public int energy = 40;
    public bool hasPowerGrid;
    public float reserve;
    public int generators;
    public int energyTarget;
    public bool marketClosed;
    public int wood = 20;
    public int stone = 15;
    public int reputation = 100;
    public int milestone = 1;
    public int served;
    public int marketLevel = 1;
    public int marketXp;
    public List<SavedBuilding> buildings = new List<SavedBuilding>();

    // Save Schema v2 (Phase 7): Story, Quests, Memory Fragments, and Time-of-Day
    public StorySaveSnapshot storyState = new StorySaveSnapshot();
    public QuestSaveSnapshot questState = new QuestSaveSnapshot();
    public List<string> discoveredMemoryIds = new List<string>();
    public float timeOfDayNormalized = 0.50f;
    public bool timeOfDayLocked;
    public string savedAt;
}

public static class SaveManager
{
    public const int CurrentSchemaVersion = 2;
    public const int MaxSlots = 3;
    public static int ActiveSlot = 1;
    public static bool PendingLoad;
#if UNITY_EDITOR
    public static string TestDirectory;
    static string DirectoryPath => TestDirectory ?? Application.persistentDataPath;
#else
    static string DirectoryPath => Application.persistentDataPath;
#endif
    public static string DefaultPath => Path.Combine(DirectoryPath, "pasar_save.json");
    public static string ActivePath => GetSlotPath(ActiveSlot);

    public static string GetSlotPath(int slot)
    {
        int clamped = Mathf.Clamp(slot, 1, MaxSlots);
        return clamped == 1
            ? DefaultPath
            : Path.Combine(DirectoryPath, $"pasar_save_slot{clamped}.json");
    }

    public static bool HasValidSave(string path = null)
    {
        return TryLoad(path ?? DefaultPath, out _);
    }

    public static bool HasValidSave(int slot)
    {
        return TryLoad(GetSlotPath(slot), out _);
    }

    public static bool HasAnyValidSave()
    {
        for (int i = 1; i <= MaxSlots; i++)
            if (HasValidSave(i)) return true;
        return false;
    }

    public static bool SaveToSlot(PasarSaveData data, int slot)
    {
        if (data == null) return false;
        if (slot < 1 || slot > MaxSlots) return false;
        if (string.IsNullOrEmpty(data.savedAt))
            data.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        if (!Save(data, GetSlotPath(slot))) return false;
        ActiveSlot = slot;
        return true;
    }

    public static bool TryLoadSlot(int slot, out PasarSaveData data)
    {
        return TryLoad(GetSlotPath(slot), out data);
    }

    public static string FormatSlotSummary(int slot)
    {
        if (!TryLoadSlot(slot, out var data))
            return $"Slot {slot}  ·  Kosong";
        int bCount = data.buildings != null ? data.buildings.Count : 0;
        string ts = string.IsNullOrEmpty(data.savedAt) ? "" : $"  ·  {data.savedAt}";
        return $"Slot {slot}  ·  Lv {data.marketLevel}  ·  {data.energy} Koin  ·  {bCount} bgn{ts}";
    }

    public static bool Save(PasarSaveData data, string path = null)
    {
        if (data == null) return false;
        if (data.version < CurrentSchemaVersion) data.version = CurrentSchemaVersion;
        try
        {
            string target = path ?? DefaultPath;
            string dir = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string temp = target + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(target)) File.Replace(temp, target, null);
            else File.Move(temp, target);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[SaveManager] Save failed: " + e.Message);
            return false;
        }
    }

    public static bool TryLoad(string path, out PasarSaveData data)
    {
        data = null;
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
        try
        {
            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return false;
            data = JsonUtility.FromJson<PasarSaveData>(json);
            if (data == null || data.version <= 0 || data.version > CurrentSchemaVersion || data.gridWidth <= 0 || data.gridHeight <= 0)
            {
                data = null;
                return false;
            }
            MigrateIfNeeded(data);
            return true;
        }
        catch
        {
            data = null;
            return false;
        }
    }

    public static void MigrateIfNeeded(PasarSaveData data)
    {
        if (data == null) return;
        if (data.buildings == null) data.buildings = new List<SavedBuilding>();
        foreach (var sb in data.buildings)
            if (sb != null && sb.hp <= 0) sb.hp = 100;
        if (data.storyState == null) data.storyState = new StorySaveSnapshot();
        if (data.questState == null) data.questState = new QuestSaveSnapshot();
        if (data.discoveredMemoryIds == null) data.discoveredMemoryIds = new List<string>();

        if (data.version < 2)
        {
            // v1 saves had no timeOfDayNormalized; default cleanly to Senja (0.50f)
            data.timeOfDayNormalized = 0.50f;
            data.timeOfDayLocked = false;
            data.version = CurrentSchemaVersion;
        }
    }
}
