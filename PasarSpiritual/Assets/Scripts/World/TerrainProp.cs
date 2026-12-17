using System.Collections.Generic;
using UnityEngine;

// Aset liar di terrain (bambu/pohon/batu/semak) yang bisa dibersihkan & tumbuh lagi.
public class TerrainProp : MonoBehaviour
{
    public enum Kind { Bamboo, Pine, Rock, Bush }

    public Kind kind;
    public float radius = 0.6f;

    public static readonly List<TerrainProp> All = new List<TerrainProp>();

    Mesh mesh;
    Material[] mats;
    Vector3 baseScale;

    void Capture()
    {
        var mf = GetComponent<MeshFilter>();
        if (mf != null) mesh = mf.sharedMesh;
        var mr = GetComponent<MeshRenderer>();
        if (mr != null) mats = mr.sharedMaterials;
        baseScale = transform.localScale;

        var r = GetComponent<Renderer>();
        if (r != null)
        {
            var b = r.bounds;
            radius = Mathf.Max(b.size.x, b.size.z) * 0.35f;
        }
    }

    void Awake() { if (mesh == null) Capture(); }
    void OnEnable() { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void Clear()
    {
        // bukan Destroy: objek disimpan sebagai cetakan untuk tumbuh lagi
        gameObject.SetActive(false);
    }

    public void GetHarvestYield(out int wood, out int stone)
    {
        wood = 0;
        stone = 0;
        switch (kind)
        {
            case Kind.Bamboo: wood = 3; break;
            case Kind.Pine: wood = 5; break;
            case Kind.Rock: stone = 4; break;
            case Kind.Bush: wood = 2; break;
        }
    }

    public static int ClearWithin(Vector3 center, float r)
    {
        int n = 0;
        for (int i = All.Count - 1; i >= 0; i--)
        {
            var p = All[i];
            if (p == null) { All.RemoveAt(i); continue; }
            var d = p.transform.position - center;
            d.y = 0f;
            if (d.magnitude <= r + p.radius)
            {
                p.Clear();
                n++;
            }
        }
        return n;
    }

    public static TerrainProp Nearest(Vector3 point, float maxDist)
    {
        TerrainProp best = null;
        float bestD = maxDist;
        for (int i = 0; i < All.Count; i++)
        {
            var p = All[i];
            if (p == null) continue;
            var d = p.transform.position - point;
            d.y = 0f;
            float dist = d.magnitude - p.radius;
            if (dist < bestD) { bestD = dist; best = p; }
        }
        return best;
    }

    // Klasifikasi anak Terrain_Custom: hanya jenis kecil yang bisa dibersihkan.
    public static int Setup(Transform root)
    {
        int added = 0;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t == root) continue;
            if (t.GetComponent<TerrainProp>() != null) continue;
            if (t.GetComponent<MeshRenderer>() == null) continue;

            string n = t.name.ToLowerInvariant();
            if (n.Contains("formation") || n.Contains("mountain") || n.Contains("ground") ||
                n.Contains("rootnode") || n.Contains("camera") || n.Contains("sun"))
                continue; // batas map & bukan aset liar

            Kind k;
            if (n.Contains("bamboo")) k = Kind.Bamboo;
            else if (n.Contains("bush")) k = Kind.Bush;
            else if (n.Contains("rock") || n.Contains("batu")) k = Kind.Rock;
            else if (n.Contains("node") || n.Contains("pinus") || n.Contains("pine")) k = Kind.Pine;
            else continue;

            var p = t.gameObject.AddComponent<TerrainProp>();
            p.kind = k;
            added++;
        }
        return added;
    }

    public static TerrainProp SpawnCopy(TerrainProp template, Vector3 pos, Transform parent)
    {
        if (template == null || template.mesh == null) return null;
        var go = new GameObject(template.kind + "_wild");
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = template.baseScale;
        var mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = template.mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterials = template.mats;
        var prop = go.AddComponent<TerrainProp>();
        prop.kind = template.kind;
        prop.mesh = template.mesh;
        prop.mats = template.mats;
        prop.baseScale = template.baseScale;
        prop.radius = template.radius;
        return prop;
    }

    public static TerrainProp RandomTemplate()
    {
        if (All.Count == 0) return null;
        return All[Random.Range(0, All.Count)];
    }
}
