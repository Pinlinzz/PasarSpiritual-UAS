using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages population caps, safe ground spawning, and pond-bound Koi/Frog spawning
/// in GameplayDemo.unity without interfering with VisitorSpawner or economy.
/// </summary>
public class LivingWorldManager : MonoBehaviour
{
    public static LivingWorldManager Instance { get; private set; }

    [Header("Phase 4 Prefabs")]
    public GameObject kitsunePrefab;
    public GameObject kodamaPrefab;
    public GameObject koiOrangeWhitePrefab;
    public GameObject koiGoldenPrefab;
    public GameObject frogPrefab;
    public GameObject tanukiPrefab;

    [Header("Population Caps")]
    public int maxKitsune = 1;
    public int maxKodama = 2;
    public int maxTanuki = 2;
    public int maxFrogs = 3;
    public int maxKoiPerPond = 2;

    readonly List<GameObject> landEntities = new List<GameObject>();
    readonly Dictionary<Building, List<GameObject>> pondKoi = new Dictionary<Building, List<GameObject>>();
    bool landSpawned;
    float refreshTimer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.OnStarted += OnSessionStarted;
    }

    void OnDestroy()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.OnStarted -= OnSessionStarted;
    }

    void OnSessionStarted()
    {
        if (!landSpawned)
        {
            SpawnInitialLandPopulation();
            landSpawned = true;
        }
        RefreshWaterFauna();
    }

    void Update()
    {
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (!landSpawned)
        {
            SpawnInitialLandPopulation();
            landSpawned = true;
        }

        refreshTimer -= Time.deltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer = 1.5f;
            RefreshWaterFauna();
        }
    }

    public int CountActiveKind(LivingWorldKind kind)
    {
        int count = 0;
        for (int i = landEntities.Count - 1; i >= 0; i--)
        {
            if (landEntities[i] == null) { landEntities.RemoveAt(i); continue; }
            var c = landEntities[i].GetComponent<LivingWorldCreature>();
            if (c != null && c.kind == kind) count++;
        }
        return count;
    }

    public void SpawnInitialLandPopulation()
    {
        SpawnUpToCap(kitsunePrefab, LivingWorldKind.Kitsune, maxKitsune, 0.95f, 8f, false);
        SpawnUpToCap(kodamaPrefab, LivingWorldKind.Kodama, maxKodama, 0.75f, 6f, false);
        SpawnUpToCap(tanukiPrefab, LivingWorldKind.Tanuki, maxTanuki, 0.85f, 7f, false);
        SpawnUpToCap(frogPrefab, LivingWorldKind.Frog, Mathf.Min(1, maxFrogs), 1.4f, 4f, true);
    }

    void SpawnUpToCap(GameObject prefab, LivingWorldKind kind, int cap, float speed, float radius, bool hopper)
    {
        if (prefab == null) return;
        int current = CountActiveKind(kind);
        for (int i = current; i < cap; i++)
        {
            if (!TryFindSafeLandPoint(out Vector3 pos)) break;
            var go = Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            var c = go.GetComponent<LivingWorldCreature>();
            if (c == null) c = go.AddComponent<LivingWorldCreature>();
            c.kind = kind;
            c.moveSpeed = speed;
            c.wanderRadius = radius;
            c.isHopper = hopper;
            c.InitAnchor(pos);
            landEntities.Add(go);
        }
    }

    public void RefreshWaterFauna()
    {
        var toRemove = new List<Building>();
        foreach (var kv in pondKoi)
            if (kv.Key == null) toRemove.Add(kv.Key);
        foreach (var b in toRemove) pondKoi.Remove(b);

        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || string.IsNullOrEmpty(b.buildingId)) continue;
            bool isPond = b.buildingId.Contains("Kolam");
            bool isCanal = b.buildingId.Contains("Canal");
            if (!isPond && !isCanal) continue;

            if (!pondKoi.TryGetValue(b, out var list))
            {
                list = new List<GameObject>();
                pondKoi[b] = list;
            }
            list.RemoveAll(item => item == null);

            int targetKoi = isPond ? maxKoiPerPond : 1;
            for (int k = list.Count; k < targetKoi; k++)
            {
                GameObject prefab = (k % 2 == 0) ? koiOrangeWhitePrefab : koiGoldenPrefab;
                if (prefab == null) prefab = koiOrangeWhitePrefab ?? koiGoldenPrefab;
                if (prefab == null) break;

                var koi = Instantiate(prefab, b.transform.position, Quaternion.identity, transform);
                var swim = koi.GetComponent<KoiSwimBehavior>();
                if (swim == null) swim = koi.AddComponent<KoiSwimBehavior>();
                swim.BindToWater(b, isPond ? 0.68f : 0.45f, isPond ? 0.03f : 0.14f);
                list.Add(koi);
            }

            // Spawn extra frog near newly placed pond if under frog cap
            if (isPond && frogPrefab != null && CountActiveKind(LivingWorldKind.Frog) < maxFrogs)
            {
                Vector3 edge = b.transform.position + new Vector3(1.25f, 0f, 0.25f);
                edge.y = GroundSampler.SampleY(edge.x, edge.z, edge.y);
                var fg = Instantiate(frogPrefab, edge, Quaternion.identity, transform);
                var fc = fg.GetComponent<LivingWorldCreature>();
                if (fc == null) fc = fg.AddComponent<LivingWorldCreature>();
                fc.kind = LivingWorldKind.Frog;
                fc.isHopper = true;
                fc.wanderRadius = 2.5f;
                fc.InitAnchor(edge);
                landEntities.Add(fg);
            }
        }
    }

    static bool TryFindSafeLandPoint(out Vector3 pos)
    {
        var gm = GridManager.Instance;
        Bounds b = gm != null ? gm.ActiveWorldBounds() : new Bounds(Vector3.zero, new Vector3(16f, 2f, 16f));

        for (int attempt = 0; attempt < 20; attempt++)
        {
            float x = Random.Range(b.min.x + 1.2f, b.max.x - 1.2f);
            float z = Random.Range(b.min.z + 1.2f, b.max.z - 1.2f);
            Vector3 cand = new Vector3(x, 0f, z);
            if (gm != null)
            {
                var cell = gm.ClosestCell(cand);
                if (gm.Blocked(cell.x, cell.y)) continue;
            }
            Physics.SyncTransforms();
            var hits = Physics.OverlapSphere(cand + Vector3.up * 0.3f, 0.45f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            bool blocked = false;
            for (int i = 0; i < hits.Length; i++)
            {
                var bldg = hits[i] != null ? hits[i].GetComponentInParent<Building>() : null;
                if (bldg != null && !BuildingPlacer.IsWalkablePathLabel(bldg.buildingId)) { blocked = true; break; }
            }
            if (blocked) continue;

            cand.y = GroundSampler.SampleY(cand.x, cand.z, 0f);
            pos = cand;
            return true;
        }
        pos = Vector3.zero;
        return false;
    }
}
