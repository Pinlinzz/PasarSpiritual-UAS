using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Aset liar tumbuh lagi berkala supaya player harus rutin membersihkan.
public class PropSpawner : MonoBehaviour
{
    public float minInterval = 20f;
    public float maxInterval = 30f;
    public int maxWild = 12;

    Transform terrain;
    float timer;
    bool running;

    void Start()
    {
        var t = GameObject.Find("Terrain_Custom");
        if (t != null) terrain = t.transform;
        timer = Random.Range(minInterval, maxInterval);
        if (GameSession.Instance != null) GameSession.Instance.OnStarted += () => running = true;
        else running = true;
    }

    public int EffectiveMaxWild
    {
        get
        {
            int tier = CurrencyManager.Instance != null ? CurrencyManager.Instance.ExpansionTier : 0;
            return maxWild + 3 * tier;
        }
    }

    void Update()
    {
        if (!running || GameSession.Instance == null || !GameSession.Instance.Started) return;
        if (TerrainProp.All.Count >= EffectiveMaxWild) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Random.Range(minInterval, maxInterval);
        Grow();
    }

    void Grow()
    {
        var tmpl = TerrainProp.RandomTemplate();
        if (tmpl == null) return;

        var gm = GridManager.Instance;
        if (gm == null) return;

        for (int tries = 0; tries < 12; tries++)
        {
            int x = Random.Range(0, gm.gridWidth);
            int y = Random.Range(0, gm.gridHeight);
            if (gm.Blocked(x, y)) continue;

            var pos = gm.CellCenter(x, y);
            if (TerrainProp.Nearest(pos, 1.2f) != null) continue;

            var prop = TerrainProp.SpawnCopy(tmpl, pos, terrain);
            if (prop != null) StartCoroutine(Grow(prop.transform));
            return;
        }
    }

    IEnumerator Grow(Transform t)
    {
        var target = t.localScale;
        t.localScale = target * 0.01f;
        float k = 0f;
        while (k < 1f)
        {
            k += Time.deltaTime / 0.7f;
            t.localScale = Vector3.Lerp(target * 0.01f, target, Mathf.SmoothStep(0f, 1f, k));
            yield return null;
        }
        t.localScale = target;
    }
}
