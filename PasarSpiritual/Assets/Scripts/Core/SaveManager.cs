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
}

[Serializable]
public class PasarSaveData
{
    public int version = 1;
    public int gridWidth = 10;
    public int gridHeight = 10;
    public int energy = 40;
    public int reputation = 100;
    public int milestone = 1;
    public int served;
    public int marketLevel = 1;
    public int marketXp;
    public List<SavedBuilding> buildings = new List<SavedBuilding>();
}

public static class SaveManager
{
    public static bool PendingLoad;
    public static string DefaultPath => Path.Combine(Application.persistentDataPath, "pasar_save.json");

    public static bool HasValidSave(string path = null)
    {
        return TryLoad(path ?? DefaultPath, out _);
    }

    public static bool Save(PasarSaveData data, string path = null)
    {
        if (data == null) return false;
        try
        {
            string target = path ?? DefaultPath;
            string dir = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(target, JsonUtility.ToJson(data, true));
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
            return data != null && data.version > 0;
        }
        catch
        {
            data = null;
            return false;
        }
    }
}
