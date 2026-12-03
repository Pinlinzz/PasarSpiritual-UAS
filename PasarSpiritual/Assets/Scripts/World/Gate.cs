using System.Collections.Generic;
using UnityEngine;

// Candi = gerbang: titik datang & pulang roh. Bisa lebih dari satu.
public class Gate : MonoBehaviour
{
    public static readonly List<Gate> All = new List<Gate>();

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
            if (g == null) continue;
            float d = (g.transform.position - p).sqrMagnitude;
            if (d < bestD) { bestD = d; best = g; }
        }
        return best;
    }

    public static Gate RandomGate()
    {
        if (All.Count == 0) return null;
        return All[Random.Range(0, All.Count)];
    }

    public static Vector3 SpawnPoint()
    {
        var g = RandomGate();
        return g != null ? g.transform.position + g.transform.forward * 1.2f : Vector3.zero;
    }
}
