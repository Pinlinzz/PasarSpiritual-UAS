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

        AssetPreview.SetPreviewTextureCacheSize(64);
        int count = 0;
        foreach (var def in placer.catalog)
        {
            if (def.prefab == null) continue;
            int id = def.prefab.GetInstanceID();
            Texture2D tex = AssetPreview.GetAssetPreview(def.prefab);
            int tries = 0;
            while (tex == null && AssetPreview.IsLoadingAssetPreview(id) && tries < 40)
            {
                System.Threading.Thread.Sleep(50);
                tex = AssetPreview.GetAssetPreview(def.prefab);
                tries++;
            }
            if (tex == null) tex = AssetPreview.GetMiniThumbnail(def.prefab);
            if (tex == null) continue;

            Texture2D readable = tex.isReadable ? tex : CopyReadable(tex);
            byte[] png = readable.EncodeToPNG();
            if (!tex.isReadable) Object.DestroyImmediate(readable);
            if (png == null) continue;

            string safe = def.label.Replace(" ", "_");
            File.WriteAllBytes(Path.Combine(outDir, safe + ".png"), png);
            count++;
        }

        AssetDatabase.Refresh();
        Debug.Log($"[ThumbnailGenerator] Generated {count} catalog thumbnails in {outDir}.");
    }

    static Texture2D CopyReadable(Texture src)
    {
        var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
        Graphics.Blit(src, rt);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        copy.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return copy;
    }
}
