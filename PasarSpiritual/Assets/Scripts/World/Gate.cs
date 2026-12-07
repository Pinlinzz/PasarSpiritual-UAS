using System.Collections.Generic;
using UnityEngine;

// Candi = gerbang: titik datang & pulang roh. Bisa lebih dari satu.
public class Gate : MonoBehaviour
{
    public static readonly List<Gate> All = new List<Gate>();
    static int nextIndex;

    void OnEnable() { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Start()
    {
        // daftar ulang dengan nama jelas
        name = name.StartsWith("Gate_") ? name : "Gate_" + name;
    }

    public static Gate Nearest(Vector3 p)
    {
        Gate best = null;
        float bestD = float.MaxValue;
        for (int i = 0; i < All.Count; i++)
        {
            var g = All[i];
            if (g == null || !g.isActiveAndEnabled) continue;
            float d = (g.transform.position - p).sqrMagnitude;
            if (d < bestD) { bestD = d; best = g; }
        }
        return best;
    }

    public static Gate RandomGate()
    {
        return NextGate();
    }

    public static Gate NextGate()
    {
        var valid = new List<Gate>();
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (All[i] == null) { All.RemoveAt(i); continue; }
            if (All[i].isActiveAndEnabled) valid.Add(All[i]);
        }
        if (valid.Count == 0) return null;
        valid.Reverse();
        var chosen = valid[nextIndex % valid.Count];
        nextIndex = (nextIndex + 1) % valid.Count;
        return chosen;
    }

    public static bool TryGetSpawnPoint(out Vector3 spawnPos)
    {
        var g = NextGate();
        if (g == null)
        {
            spawnPos = Vector3.zero;
            return false;
        }
        spawnPos = ResolveSpawnPointForGate(g);
        return true;
    }

    public static Vector3 ResolveSpawnPointForGate(Gate g, float lateralJitter = 0.35f)
    {
        if (g == null) return Vector3.zero;

        float dist = 1.2f;
        var col = g.GetComponentInChildren<Collider>();
        if (col != null)
        {
            float half = Mathf.Max(col.bounds.extents.x, col.bounds.extents.z);
            dist = Mathf.Max(1.2f, half + 0.6f);
        }

        Vector3[] dirs = { g.transform.forward, -g.transform.forward, g.transform.right, -g.transform.right };
        for (int i = 0; i < dirs.Length; i++)
        {
            Vector3 d = dirs[i];
            d.y = 0f;
            if (d.sqrMagnitude < 0.001f) continue;
            d.Normalize();

            Vector3 candidate = g.transform.position + d * dist;
            if (!IsValidSpawnPoint(candidate, g)) continue;

            if (lateralJitter > 0.01f)
            {
                Vector3 right = new Vector3(d.z, 0f, -d.x);
                float[] offsets = { Random.Range(-lateralJitter, lateralJitter), -lateralJitter, lateralJitter };
                for (int j = 0; j < offsets.Length; j++)
                {
                    Vector3 jittered = candidate + right * offsets[j];
                    if (IsValidSpawnPoint(jittered, g))
                        return jittered;
                }
            }
            return candidate;
        }

        return g.transform.position + g.transform.forward * dist;
    }

    static bool IsValidSpawnPoint(Vector3 worldPos, Gate selfGate)
    {
        var gm = GridManager.Instance;
        if (gm != null)
        {
            var b = gm.ActiveWorldBounds();
            if (worldPos.x < b.min.x || worldPos.x > b.max.x || worldPos.z < b.min.z || worldPos.z > b.max.z)
                return false;
            var cell = gm.ClosestCell(worldPos);
            if (gm.Blocked(cell.x, cell.y)) return false;
        }

        Physics.SyncTransforms();
        var hits = Physics.OverlapSphere(worldPos + Vector3.up * 0.4f, 0.35f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            var c = hits[i];
            if (c == null) continue;
            if (selfGate != null && c.transform.IsChildOf(selfGate.transform)) continue;
            if (c.GetComponentInParent<Visitor>() != null) continue;
            if (c.GetComponentInParent<LockedAreaFog>() != null) continue;
            var bldg = c.GetComponentInParent<Building>();
            if (bldg != null && !BuildingPlacer.IsWalkablePathLabel(bldg.buildingId)) return false;
        }
        return true;
    }

    public static Vector3 SpawnPoint()
    {
        return TryGetSpawnPoint(out var p) ? p : Vector3.zero;
    }
}
