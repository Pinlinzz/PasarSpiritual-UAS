using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }
    
    [Header("Grid Settings")]
    public int gridWidth = 10;   // lahan yang sudah terbuka
    public int gridHeight = 10;
    public float tileSize = 2f;
    public int maxWidth = 20;    // batas lahan maksimal (ukuran array)
    public int maxHeight = 20;
    public Vector3 worldOffset = Vector3.zero;

    private Building[,] grid;
    private bool[,] pathGrid;

    // offset simetris: saat Expand(step) dipanggil, offX/offY berkurang step/2
    // sehingga bangunan yang sudah ada tetap berada di koordinat dunia yang persis sama.
    private int offX, offY;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        InitForTest();
    }

    public void InitForTest()
    {
        Instance = this;
        maxWidth = Mathf.Max(maxWidth, gridWidth);
        maxHeight = Mathf.Max(maxHeight, gridHeight);
        grid = new Building[maxWidth, maxHeight];
        pathGrid = new bool[maxWidth, maxHeight];
        offX = (maxWidth - gridWidth) / 2;
        offY = (maxHeight - gridHeight) / 2;
        if (Application.isPlaying && FindFirstObjectByType<LockedAreaFog>() == null)
            new GameObject("LockedAreaFog").AddComponent<LockedAreaFog>();
    }

    public bool FullyExpanded => gridWidth >= maxWidth && gridHeight >= maxHeight;
    public event System.Action OnGridExpanded;

    public bool Expand(int step = 2, bool silent = false)
    {
        if (FullyExpanded) return false;
        int prevW = gridWidth, prevH = gridHeight;
        gridWidth = Mathf.Min(maxWidth, gridWidth + step);
        gridHeight = Mathf.Min(maxHeight, gridHeight + step);
        int growX = gridWidth - prevW;
        int growY = gridHeight - prevH;
        offX = Mathf.Max(0, offX - growX / 2);
        offY = Mathf.Max(0, offY - growY / 2);
        OnGridExpanded?.Invoke();
        if (!silent) AudioManager.Cue(SfxId.Place);
        if (!silent) GameplayEvents.EmitAreaExpanded(gridWidth, gridHeight);
        return true;
    }

    public Bounds ActiveWorldBounds()
    {
        Vector3 min = GridToWorld(0, 0) - new Vector3(tileSize * 0.5f, 0f, tileSize * 0.5f);
        Vector3 max = GridToWorld(gridWidth - 1, gridHeight - 1) + new Vector3(tileSize * 0.5f, 4f, tileSize * 0.5f);
        var b = new Bounds();
        b.SetMinMax(min, max);
        return b;
    }

    public bool CanPlaceBounds(Bounds candidate, Building ignore = null, bool candidateIsWalkablePath = false)
    {
        var active = ActiveWorldBounds();
        if (candidate.min.x < active.min.x - 0.01f || candidate.max.x > active.max.x + 0.01f ||
            candidate.min.z < active.min.z - 0.01f || candidate.max.z > active.max.z + 0.01f)
            return false;

        foreach (var b in FindObjectsByType<Building>(FindObjectsSortMode.None))
        {
            if (b == null || !b.placed || b == ignore || (ignore != null && b.gameObject == ignore.gameObject)) continue;
            if (b.isWalkablePath && !candidateIsWalkablePath) continue;
            var r = b.GetComponentInChildren<Renderer>();
            if (r == null) continue;
            Bounds other = r.bounds;
            // Shrink 2cm agar bangunan bisa nempel rapat (flush) tanpa dianggap overlap
            other.Expand(-0.04f);
            if (candidate.Intersects(other)) return false;
        }
        return true;
    }

    public bool IsPath(int x, int y) => InBounds(x, y) && pathGrid[x + offX, y + offY];

    // grid di-center di worldOffset (default origin)
    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3((x + offX - maxWidth * 0.5f + 0.5f) * tileSize, 0f, (y + offY - maxHeight * 0.5f + 0.5f) * tileSize) + worldOffset;
    }

    public bool WorldToGrid(Vector3 worldPos, out int x, out int y)
    {
        Vector3 local = worldPos - worldOffset;
        x = Mathf.RoundToInt(local.x / tileSize + maxWidth * 0.5f - 0.5f) - offX;
        y = Mathf.RoundToInt(local.z / tileSize + maxHeight * 0.5f - 0.5f) - offY;
        return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
    }
    
    public bool CanPlace(int x, int y, int sizeX, int sizeY)
    {
        for (int i = 0; i < sizeX; i++)
            for (int j = 0; j < sizeY; j++)
            {
                int checkX = x + i;
                int checkY = y + j;
                if (checkX < 0 || checkY < 0 || checkX >= gridWidth || checkY >= gridHeight) return false;
                if (grid[checkX + offX, checkY + offY] != null) return false;
            }
        return true;
    }
    
    public void PlaceBuilding(Building building, int x, int y)
    {
        for (int i = 0; i < building.sizeX; i++)
            for (int j = 0; j < building.sizeY; j++)
            {
                if (building.isWalkablePath) pathGrid[x + i + offX, y + j + offY] = true;
                else grid[x + i + offX, y + j + offY] = building;
            }
    }

    public void RemoveBuilding(Building building)
    {
        for (int i = 0; i < maxWidth; i++)
            for (int j = 0; j < maxHeight; j++)
                if (grid[i, j] == building) grid[i, j] = null;
    }

    public bool InBounds(int x, int y) => x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
    public bool Blocked(int x, int y) => !InBounds(x, y) || grid[x + offX, y + offY] != null;

    // sel asal sebuah bangunan (untuk batal-pindah); (-1,-1) kalau tidak terdaftar
    public Vector2Int CellOf(Building b)
    {
        for (int i = 0; i < maxWidth; i++)
            for (int j = 0; j < maxHeight; j++)
                if (grid[i, j] == b) return new Vector2Int(i - offX, j - offY);
        return new Vector2Int(-1, -1);
    }

    public Vector3 CellCenter(int x, int y) => GridToWorld(x, y);

    // sel terdekat walau kursor di luar grid (biar ghost tetap mengikuti)
    public Vector2Int ClosestCell(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / tileSize + maxWidth * 0.5f - 0.5f) - offX;
        int y = Mathf.RoundToInt(worldPos.z / tileSize + maxHeight * 0.5f - 0.5f) - offY;
        return new Vector2Int(Mathf.Clamp(x, 0, gridWidth - 1), Mathf.Clamp(y, 0, gridHeight - 1));
    }
}
