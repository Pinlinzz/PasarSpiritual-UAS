using UnityEngine;

public class VisitorSpawner : MonoBehaviour
{
    public GameObject[] visitorPrefabs;
    public Vector3 spawnPoint = new Vector3(0, 0, -20);
    public float spawnInterval = 6f;
    public int maxConcurrent = 6;

    float timer;
    int alive;

    void Update()
    {
        // NPC baru datang setelah player menekan Start dan pasar terbuka
        if (GameSession.Instance != null && !GameSession.Instance.Started) return;
        if (MarketState.Instance != null && !MarketState.Instance.IsOpen) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval && alive < maxConcurrent && visitorPrefabs.Length > 0)
        {
            timer = 0f;
            var prefab = visitorPrefabs[Random.Range(0, visitorPrefabs.Length)];
            var spawnPos = Gate.SpawnPoint();
            if (spawnPos == Vector3.zero) spawnPos = spawnPoint;
            spawnPos.y = GroundSampler.SampleY(spawnPos.x, spawnPos.z, spawnPos.y);
            var go = Instantiate(prefab, spawnPos, Quaternion.identity);
            var v = go.GetComponent<Visitor>();
            if (v) v.desiredItem = RandomItem();
            alive++;
            // decrement on destroy via callback
            go.AddComponent<DeathNotifier>().OnDeath = () => alive--;
        }
    }

    // roh cuma mau barang yang benar-benar diproduksi di pasar
    static string RandomItem()
    {
        var names = new System.Collections.Generic.List<string>();
        foreach (var pb in FindObjectsOfType<ProductionBuilding>())
            if (!string.IsNullOrEmpty(pb.itemName) && !names.Contains(pb.itemName)) names.Add(pb.itemName);
        return names.Count == 0 ? "Kain Batik" : names[Random.Range(0, names.Count)];
    }
}

public class DeathNotifier : MonoBehaviour
{
    public System.Action OnDeath;
    void OnDestroy() { OnDeath?.Invoke(); }
}
