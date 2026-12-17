using System.IO;
using UnityEditor;
using UnityEngine;

public static class ThumbnailGenerator
{
    [MenuItem("PasarSpiritual/Generate Catalog Thumbnails")]
    public static void GenerateAll() => Generate(overwriteExisting: true);

    [MenuItem("PasarSpiritual/Generate Missing Catalog Thumbnails")]
    public static void GenerateMissing() => Generate(overwriteExisting: false);

    static void Generate(bool overwriteExisting)
    {
        string outDir = "Assets/Resources/Thumbnails";
        Directory.CreateDirectory(outDir);

        var placer = Object.FindFirstObjectByType<BuildingPlacer>();
        if (placer == null)
        {
            Debug.LogWarning("[ThumbnailGenerator] BuildingPlacer not found in active scene.");
            return;
        }

        var util = new PreviewRenderUtility();
        util.cameraFieldOfView = 30f;
        util.lights[0].intensity = 1.4f;
        util.lights[0].transform.rotation = Quaternion.Euler(45f, 35f, 0f);
        util.lights[1].intensity = 0.6f;

        int count = 0;
        try
        {
            foreach (var def in placer.catalog)
            {
                if (def.prefab == null) continue;
                string safe = def.label.Replace(" ", "_");
                string targetPath = Path.Combine(outDir, safe + ".png");
                if (!overwriteExisting && File.Exists(targetPath)) continue;

                Texture2D tex = RenderPrefab(util, def.prefab, 128);
                if (tex == null) continue;

                byte[] png = tex.EncodeToPNG();
                Object.DestroyImmediate(tex);
                if (png == null) continue;

                File.WriteAllBytes(targetPath, png);
                count++;
            }
        }
        finally
        {
            util.Cleanup();
        }

        AssetDatabase.Refresh();
        Debug.Log($"[ThumbnailGenerator] Generated {count} catalog thumbnails in {outDir} (overwrite={overwriteExisting}).");
    }

    static Texture2D RenderPrefab(PreviewRenderUtility util, GameObject prefab, int size)
    {
        var inst = Object.Instantiate(prefab);
        inst.transform.position = Vector3.zero;
        inst.transform.rotation = Quaternion.Euler(0f, 35f, 0f);

        var rs = inst.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) { Object.DestroyImmediate(inst); return null; }

        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);

        float radius = Mathf.Max(0.5f, b.extents.magnitude);
        float dist = radius * 2.6f;
        util.camera.transform.position = b.center + new Vector3(0f, radius * 0.6f, -dist);
        util.camera.transform.LookAt(b.center);
        util.camera.nearClipPlane = 0.1f;
        util.camera.farClipPlane = dist * 4f;

        util.BeginPreview(new Rect(0, 0, size, size), GUIStyle.none);
        foreach (var mf in inst.GetComponentsInChildren<MeshFilter>())
        {
            var mr = mf.GetComponent<MeshRenderer>();
            if (mf.sharedMesh == null || mr == null) continue;
            for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
            {
                var mat = s < mr.sharedMaterials.Length ? mr.sharedMaterials[s] : mr.sharedMaterial;
                if (mat != null) util.DrawMesh(mf.sharedMesh, mf.transform.localToWorldMatrix, mat, s);
            }
        }
        util.camera.Render();
        Texture rt = util.EndPreview();

        var prev = RenderTexture.active;
        RenderTexture.active = rt as RenderTexture;
        var outTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        outTex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
        outTex.Apply();
        RenderTexture.active = prev;

        Object.DestroyImmediate(inst);
        return outTex;
    }
}
