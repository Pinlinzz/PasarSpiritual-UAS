using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingPlacer : MonoBehaviour
{
    [System.Serializable]
    public class Def
    {
        public string label;
        public string labelEn;            // padanan Bahasa Inggris (siap untuk localization)
        public GameObject prefab;
        public int cost = 10;
        public int woodCost;
        public int stoneCost;
        public float scale = 1f;          // absolute localScale (lihat Asset-Import-Rules §7)
        public bool production;
        public string item;
        public string kind;               // "Essential" / "Dekoratif" / "Nature" / "Jalan"
        public bool gate;                 // monumen teleport / gerbang pengunjung
        public int rewardMin = 3, rewardMax = 7;   // spirit per transaksi dari aset ini
        public int appealBonus = -1;      // -1 = fallback ke DefaultAppealFor(label)
        public int unlockLevel = 1;
    }

    public static BuildingPlacer Instance { get; private set; }

    public Def[] catalog = new Def[0];
    public Color validColor = new Color(0.2f, 1f, 0.3f, 1f);
    public Color invalidColor = new Color(1f, 0.25f, 0.2f, 1f);
    public bool Cleaning;
    public int cleanCost = 5;

    GameObject ghost;
    int sel = -1, gx, gy;
    bool canPlace;
    Camera cam;
    Vector3 ghostOffset;
    float yaw;                                  // rotasi 90° untuk ghost / aset
    Vector3 lastPaintPos = new Vector3(9999f, 0f, 9999f);

    // mode pindah aset: bangunan asli dipakai sebagai ghost
    Building moving;
    Vector3 moveHomePos;
    Quaternion moveHomeRot;
    Vector2Int moveHomeCell;
    Vector3 moveOffset;
    readonly System.Collections.Generic.Dictionary<Renderer, Color> savedTint = new System.Collections.Generic.Dictionary<Renderer, Color>();

    public int SelectedIndex => sel;
    public bool Busy => sel >= 0 || moving != null;   // ada ghost / aset yang sedang dipindah
    public static int EscConsumedFrame { get; private set; }

    void Awake()
    {
        Instance = this;
        cam = Camera.main;
    }

    public void Select(int index)
    {
        Cancel();
        if (index < 0 || index >= catalog.Length) return;
        var d = catalog[index];
        if (TutorialOverrideProfile.Active != null && !TutorialOverrideProfile.Active.IsBuildingAllowed(d.label))
        {
            FloatingText.Show(Vector3.up * 1.5f, "Selesaikan langkah tutorial saat ini dulu.");
            return;
        }
        sel = index;
        yaw = 0f;
        ghost = Instantiate(d.prefab);
        ghost.transform.position = Vector3.zero;
        ghost.transform.localScale = Vector3.one * d.scale;
        ghostOffset = MeasureOffset(ghost);
        foreach (var c in ghost.GetComponentsInChildren<Collider>()) c.enabled = false;
        ghost.SetActive(false);
    }

    // supaya titik jangkar model pas di tengah sel dan kaki model menyentuh tanah
    static Vector3 MeasureOffset(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return Vector3.zero;
        var b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        // relatif ke posisi objek, BUKAN koordinat dunia — kalau pakai world,
        // aset yang sudah berdiri di (x,z) melompat ke 0,0,0 saat dipindah
        return go.transform.position - new Vector3(b.center.x, b.min.y, b.center.z);
    }

    public void Cancel()
    {
        if (ghost) Destroy(ghost);
        ghost = null;
        sel = -1;
    }

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        if (HudUI.Paused || HudUI.CatalogOpen || PasarBookUI.IsOpen || VillageTradeUI.IsOpen) return;   // jangan pakai Time.timeScale / blokir input saat menu terbuka

        if (Cleaning)
        {
            HandleCleaning();
            return;
        }

        if (moving != null) { HandleMove(); return; }

        if (sel < 0)
        {
            if (IsPointerOverUI()) return;
            if (Input.GetMouseButtonDown(1)) TrySell();
            else if (Input.GetMouseButtonDown(0)) TryPickUp();
            return;
        }

        var d = catalog[sel];
        bool isPaint = d.label.Contains("Path") || d.label.Contains("Canal") || d.label.Contains("Kolam") || d.label.Contains("Bridge") || d.label.Contains("Jembatan");
        if (TutorialOverrideProfile.Active != null && TutorialOverrideProfile.Active.RestrictPathDragToSingleTile)
            isPaint = false;
        var ray = cam.ScreenPointToRay(Input.mousePosition);
        Vector3 hitPoint;
        if (Physics.Raycast(ray, out var terrainHit, 300f))
        {
            hitPoint = terrainHit.point;
        }
        else
        {
            var groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (!groundPlane.Raycast(ray, out float enter)) { ghost.SetActive(false); return; }
            hitPoint = ray.GetPoint(enter);
        }

        // Fluid micro-snap 0.25m agar bangunan bisa nempel rapat seperti Oboro no Ichi
        float snap = 0.25f;
        float sx = Mathf.Round(hitPoint.x / snap) * snap;
        float sz = Mathf.Round(hitPoint.z / snap) * snap;
        Vector3 snapped = new Vector3(
            sx,
            GroundSampler.SampleY(sx, sz, 0f),
            sz);
        var cell = GridManager.Instance.ClosestCell(snapped);
        gx = cell.x; gy = cell.y;

        if (Input.GetKeyDown(KeyCode.T)) yaw = Mathf.Repeat(yaw + 90f, 360f);

        ghost.SetActive(true);
        ghost.transform.position = snapped + ghostOffset;
        ghost.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        var gr = ghost.GetComponentInChildren<Renderer>();
        Bounds gb = gr != null ? gr.bounds : new Bounds(snapped, Vector3.one);
        bool afford = CurrencyManager.Instance == null || CurrencyManager.Instance.CanAfford(d.cost, d.woodCost, d.stoneCost);
        bool isWalkable = IsWalkablePathLabel(d.label);
        canPlace = GridManager.Instance.CanPlaceBounds(gb, null, isWalkable) && afford && CanPlaceTutorialPath(d.label);
        Tint(ghost, canPlace ? validColor : invalidColor);

        if (Input.GetMouseButtonUp(0)) lastPaintPos = new Vector3(9999f, 0f, 9999f);
        if (!IsPointerOverUI())
        {
            if (isPaint)
            {
                if (Input.GetMouseButton(0) && canPlace && Vector3.Distance(snapped, lastPaintPos) >= 0.75f)
                {
                    lastPaintPos = snapped;
                    Place(d, gx, gy);
                }
            }
            else if (Input.GetMouseButtonDown(0) && canPlace)
            {
                Place(d, gx, gy);
            }
        }
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (Input.GetKeyDown(KeyCode.Escape)) EscConsumedFrame = Time.frameCount;
            Cancel();
        }
    }

    // klik kiri aset milik player → prioritaskan interaksi spirit/NPC, lalu pilih stan atau angkat bangunan
    void TryPickUp()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        var ray = cam.ScreenPointToRay(Input.mousePosition);

        var npcHits = Physics.SphereCastAll(ray, 0.45f, 200f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        if (npcHits != null && npcHits.Length > 0)
        {
            System.Array.Sort(npcHits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var nh in npcHits)
            {
                var lw = nh.collider.GetComponentInParent<LivingWorldCreature>();
                if (lw != null)
                {
                    lw.Interact();
                    return;
                }
                var vis = nh.collider.GetComponentInParent<Visitor>();
                if (vis != null)
                {
                    vis.Interact();
                    return;
                }
            }
        }

        if (!Physics.Raycast(ray, out var hit, 200f))
        {
            if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
            return;
        }
        var b = hit.collider.GetComponentInParent<Building>();
        if (b == null || !b.placed)
        {
            if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
            return;
        }

        var prod = b.GetComponent<ProductionBuilding>();
        if (prod != null && StallUpgradeCardUI.Instance != null)
        {
            StallUpgradeCardUI.Instance.Show(prod);
            return; // pilih dulu supaya kartu Upgrade bisa diklik; pindah lewat tombol "Pindah"
        }

        BeginMove(b);
    }

    public void BeginMove(Building b)
    {
        if (b == null || !b.placed) return;
        Cancel();
        if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
        moving = b;
        moveHomePos = b.transform.position;
        moveHomeRot = b.transform.rotation;
        moveHomeCell = GridManager.Instance.CellOf(b);
        GridManager.Instance.RemoveBuilding(b);
        moveOffset = MeasureOffset(b.gameObject);
        savedTint.Clear();
        foreach (var r in b.GetComponentsInChildren<Renderer>())
        {
            if (r.material != null && r.material.HasProperty("_Color"))
                savedTint[r] = r.material.color;
        }
        foreach (var c in b.GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    void HandleMove()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            if (Input.GetKeyDown(KeyCode.Escape)) EscConsumedFrame = Time.frameCount;
            CancelMove();
            return;
        }
        if (Input.GetKeyDown(KeyCode.T)) moving.transform.Rotate(0f, 90f, 0f);

        var ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 300f)) return;

        float snap = 0.25f;
        float mx = Mathf.Round(hit.point.x / snap) * snap;
        float mz = Mathf.Round(hit.point.z / snap) * snap;
        Vector3 snapped = new Vector3(
            mx,
            GroundSampler.SampleY(mx, mz, 0f),
            mz);
        var cell = GridManager.Instance.ClosestCell(snapped);

        moving.transform.position = snapped + moveOffset;
        var mr = moving.GetComponentInChildren<Renderer>();
        Bounds mb = mr != null ? mr.bounds : new Bounds(snapped, Vector3.one);
        bool ok = GridManager.Instance.CanPlaceBounds(mb, moving, moving.isWalkablePath);
        Tint(moving.gameObject, ok ? validColor : invalidColor);

        if (IsPointerOverUI() || !Input.GetMouseButtonDown(0) || !ok) return;

        GridManager.Instance.PlaceBuilding(moving, cell.x, cell.y);
        float extent = Mathf.Max(moving.sizeX, moving.sizeY) * GridManager.Instance.tileSize * 0.55f;
        TerrainProp.ClearWithin(moving.transform.position, extent);
        EndMove();
    }

    void CancelMove()
    {
        moving.transform.position = moveHomePos;
        moving.transform.rotation = moveHomeRot;
        if (moveHomeCell.x >= 0) GridManager.Instance.PlaceBuilding(moving, moveHomeCell.x, moveHomeCell.y);
        EndMove();
    }

    void EndMove()
    {
        foreach (var c in moving.GetComponentsInChildren<Collider>()) c.enabled = true;
        foreach (var kv in savedTint)
        {
            if (kv.Key != null && kv.Key.material != null && kv.Key.material.HasProperty("_Color"))
                kv.Key.material.color = kv.Value;
        }
        savedTint.Clear();
        moving = null;
        if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.Hide();
    }

    public static bool IsWalkablePathLabel(string label)
    {
        if (string.IsNullOrEmpty(label)) return false;
        return label.Contains("Path") || label.Contains("Bridge") || label.Contains("Jembatan");
    }

    public static int GetAppealBonus(Def d)
    {
        if (d == null) return 0;
        return d.appealBonus >= 0 ? d.appealBonus : DefaultAppealFor(d.label);
    }

    static int DefaultAppealFor(string label)
    {
        if (string.IsNullOrEmpty(label)) return 0;
        if (label.Contains("Pendopo Agung")) return 20;
        if (label.Contains("Pendopo") || label.Contains("Menara")) return 15;
        if (label.Contains("Gazebo") || label.Contains("Kolam")) return 12;
        if (label.Contains("Lampu") || label.Contains("Lampion") || label.Contains("Lantern") || label.Contains("Sumur")) return 8;
        return 0;
    }

    static ItemType ItemTypeFor(string item)
    {
        if (!string.IsNullOrEmpty(item) && item.Contains("Batik")) return ItemType.Batik;
        if (!string.IsNullOrEmpty(item) && item.Contains("Dupa")) return ItemType.Dupa;
        return ItemType.Sesaji;
    }

    public bool CanPlaceTutorialPath(string label)
    {
        var tut = TutorialOverrideProfile.Active;
        if (tut == null || !tut.IsTutorialScene || !tut.RestrictPathDragToSingleTile) return true;
        if (!IsWalkablePathLabel(label)) return true;

        int count = 0;
        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b != null && b.placed && (b.isWalkablePath || IsWalkablePathLabel(b.buildingId)))
                count++;
        }
        return count < tut.MaxTutorialPathsAllowed;
    }

    void Place(Def d, int x, int y)
    {
        if (!CanPlaceTutorialPath(d.label))
        {
            Vector3 warnPos = ghost != null ? ghost.transform.position : GridManager.Instance.GridToWorld(x, y);
            FloatingText.Show(warnPos + Vector3.up * 1.2f, $"Batas latihan: maks {TutorialOverrideProfile.Active.MaxTutorialPathsAllowed} Path Batu");
            return;
        }
        if (CurrencyManager.Instance != null && !CurrencyManager.Instance.SpendResources(d.cost, d.woodCost, d.stoneCost)) return;
        Vector3 spawnPos = ghost != null ? ghost.transform.position : (GridManager.Instance.GridToWorld(x, y) + ghostOffset);
        var go = InstantiateBuilding(d, x, y, spawnPos, yaw, 1);
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.RecalculateWarehouseBonus();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxId.Place);
        if (MarketState.Instance != null) MarketState.Instance.RecalculateTotalAppeal();
        if (go != null) TweenJuice.PlayPopIn(go.transform);
        GameplayEvents.EmitBuildingPlaced(d.label, d.kind, d.production, d.item);
    }

    public Building SpawnSaved(SavedBuilding sb)
    {
        if (sb == null || string.IsNullOrEmpty(sb.buildingId)) return null;
        Def match = null;
        foreach (var d in catalog)
            if (d != null && d.label == sb.buildingId) { match = d; break; }
        if (match == null || match.prefab == null) return null;

        Vector3 pos = sb.hasWorldPos
            ? new Vector3(sb.posX, GroundSampler.SampleY(sb.posX, sb.posZ, 0f), sb.posZ)
            : GridManager.Instance.GridToWorld(sb.cellX, sb.cellY);
        var go = InstantiateBuilding(match, sb.cellX, sb.cellY, pos, sb.yaw, Mathf.Max(1, sb.level));
        var b = go != null ? go.GetComponent<Building>() : null;
        if (b != null) b.hp = sb.hp > 0 ? Mathf.Clamp(sb.hp, 1, Building.MaxHp) : Building.MaxHp;
        return b;
    }

    GameObject InstantiateBuilding(Def d, int x, int y, Vector3 spawnPos, float rotY, int level)
    {
        var go = Instantiate(d.prefab, spawnPos, Quaternion.identity);
        go.transform.localScale = Vector3.one * d.scale;
        go.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        Building b = d.production
            ? (Building)(go.GetComponent<ProductionBuilding>() ?? go.AddComponent<ProductionBuilding>())
            : (go.GetComponent<Building>() ?? go.AddComponent<Building>());
        b.buildingId = d.label;
        b.cost = d.cost;
        b.woodCost = d.woodCost;
        b.stoneCost = d.stoneCost;
        b.placed = true;
        b.appealBonus = GetAppealBonus(d);
        if (IsWalkablePathLabel(d.label))
            b.isWalkablePath = true;
        if (go.GetComponentInChildren<Collider>() == null)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                var bounds = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) bounds.Encapsulate(rs[i].bounds);
                var bc = go.AddComponent<BoxCollider>();
                bc.center = go.transform.InverseTransformPoint(bounds.center);
                bc.size = bounds.size / Mathf.Max(0.0001f, go.transform.lossyScale.x);
            }
        }
        if (d.production)
        {
            var p = b as ProductionBuilding ?? go.GetComponent<ProductionBuilding>() ?? go.AddComponent<ProductionBuilding>();
            p.buildingId = d.label;
            p.itemName = d.item;
            p.itemType = ItemTypeFor(d.item);
            p.cost = d.cost;
            p.placed = true;
            p.level = Mathf.Clamp(level, 1, p.maxLevel);
            p.rewardMin = d.rewardMin;
            p.rewardMax = d.rewardMax;
            b = p;
        }
        GridManager.Instance.PlaceBuilding(b, x, y);
        if (d.label == CurrencyManager.SpringId)
        {
            go.AddComponent<SpiritSpring>();
            if (CurrencyManager.Instance != null) CurrencyManager.Instance.RefreshDemand();
        }

        // monumen teleport yang dibeli player juga jadi gerbang baru
        if (d.gate) PasarWorld.RegisterGate(go);

        // aset liar di area bangunan otomatis hilang
        float extent = Mathf.Max(b.sizeX, b.sizeY) * GridManager.Instance.tileSize * 0.55f;
        TerrainProp.ClearWithin(go.transform.position, extent);
        return go;
    }

    IEnumerator FadeIn(Transform t)
    {
        var target = t.localScale;
        t.localScale = target * 0.92f;
        float k = 0f;
        while (k < 1f)
        {
            k += Time.deltaTime / 0.25f;
            t.localScale = Vector3.Lerp(target * 0.92f, target, Mathf.SmoothStep(0f, 1f, k));
            yield return null;
        }
        t.localScale = target;
    }

    public void ToggleCleaning()
    {
        Cleaning = !Cleaning;
        if (Cleaning) Cancel();
    }

    void HandleCleaning()
    {
        if (IsPointerOverUI() || Input.GetKeyDown(KeyCode.Escape)) return;
        if (!Input.GetMouseButtonDown(0)) return;

        var ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 200f)) return;

        var prop = TerrainProp.Nearest(hit.point, 2.5f);
        if (prop == null) return;

        if (CurrencyManager.Instance == null || !CurrencyManager.Instance.Spend(cleanCost))
        {
            FloatingText.Show(hit.point + Vector3.up, $"Koin kurang. Butuh {cleanCost} Koin.");
            AudioManager.Cue(SfxId.Warning);
            return;
        }

        prop.GetHarvestYield(out int woodGain, out int stoneGain);
        prop.Clear();
        int wAdded = CurrencyManager.Instance.AddWood(woodGain);
        int sAdded = CurrencyManager.Instance.AddStone(stoneGain);
        string msg = $"-{cleanCost} Koin";
        if (wAdded > 0) msg += " · +" + wAdded + " Kayu";
        if (sAdded > 0) msg += " · +" + sAdded + " Batu";
        FloatingText.Show(prop.transform.position + Vector3.up * 0.8f, msg);
    }

    public void TrySellBuilding(Building b)
    {
        if (b == null || !b.placed) return;
        if (TutorialOverrideProfile.Active != null && !TutorialOverrideProfile.Active.CanSellBuilding(b))
        {
            FloatingText.Show(b.transform.position + Vector3.up * 1.2f, "Bangunan ini belum boleh dijual saat langkah tutorial ini.");
            return;
        }
        b.placed = false;
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.RefreshDemand();
        if (StallUpgradeCardUI.Instance != null) StallUpgradeCardUI.Instance.OnBuildingRemoved(b);
        if (GridManager.Instance != null) GridManager.Instance.RemoveBuilding(b);
        if (CurrencyManager.Instance != null)
        {
            int refundE = Mathf.Max(1, Mathf.RoundToInt(b.cost * 0.4f));
            int refundW = Mathf.FloorToInt(b.woodCost * 0.4f);
            int refundS = Mathf.FloorToInt(b.stoneCost * 0.4f);
            CurrencyManager.Instance.Earn(refundE);
            if (refundW > 0) CurrencyManager.Instance.AddWood(refundW);
            if (refundS > 0) CurrencyManager.Instance.AddStone(refundS);
            CurrencyManager.Instance.RecalculateWarehouseBonus();
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxId.Sell);
        if (Application.isPlaying) Destroy(b.gameObject);
        else DestroyImmediate(b.gameObject);
        if (MarketState.Instance != null) MarketState.Instance.RecalculateTotalAppeal();
    }

    void TrySell()
    {
        var ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 200f)) return;
        var b = hit.collider.GetComponentInParent<Building>();
        if (b == null) return;
        TrySellBuilding(b);
    }

    static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    static void Tint(GameObject go, Color c)
    {
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            var m = r.material;
            if (m.HasProperty("_Color")) m.color = c;
        }
    }
}
