using System.IO;
using UnityEditor;
using UnityEngine;

public static class ThumbnailGenerator
{
    [MenuItem("PasarSpiritual/Generate Catalog Thumbnails")]
    public static void GenerateAll()
    {
        string outDir = "Assets/Resources/Thumbnails";
        Directory.CreateDirectory(outDir);

        var placer = Object.FindFirstObjectByType<BuildingPlacer>();
        if (placer == null)
        {
            Debug.LogWarning("[ThumbnailGenerator] BuildingPlacer not found in active scene.");
            return;
        }

        int count = 0;
        foreach (var def in placer.catalog)
        {
            if (def.prefab == null) continue;
            Texture2D tex = AssetPreview.GetAssetPreview(def.prefab);
            if (tex == null) tex = AssetPreview.GetMiniThumbnail(def.prefab);
            if (tex == null) continue;

            byte[] png = tex.EncodeToPNG();
            if (png == null) continue;
            string safe = def.label.Replace(" ", "_");
            File.WriteAllBytes(Path.Combine(outDir, safe + ".png"), png);
            count++;
        }

        AssetDatabase.Refresh();
        Debug.Log($"[ThumbnailGenerator] Generated {count} catalog thumbnails in {outDir}.");
    }
}
