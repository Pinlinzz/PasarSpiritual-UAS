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
        int lv = CurrencyManager.Instance != null ? CurrencyManager.Instance.MarketLevel : 1;
        int todBonus = TimeOfDayController.Instance != null ? TimeOfDayController.Instance.GetVisitorFlowModifier() : 0;
        int festBonus = MarketEventManager.Instance != null && MarketEventManager.Instance.IsFestivalActive ? 3 : 0;
        int progBonus = MarketEventManager.GetProgressiveMaxConcurrentBonus(lv);
        int effectiveMax = Mathf.Max(2, maxConcurrent + BuildingEffects.GetExtraVisitorCapacity() + todBonus + festBonus + progBonus);
        float effectiveInterval = Mathf.Max(2.2f, spawnInterval - MarketEventManager.GetProgressiveSpawnIntervalReduction(lv));
        if (timer >= effectiveInterval && alive < effectiveMax && visitorPrefabs.Length > 0)
        {
            timer = 0f;
            var prefab = visitorPrefabs[Random.Range(0, visitorPrefabs.Length)];
            if (!Gate.TryGetSpawnPoint(out var spawnPos)) spawnPos = spawnPoint;
            spawnPos.y = GroundSampler.SampleY(spawnPos.x, spawnPos.z, spawnPos.y);
            var go = Instantiate(prefab, spawnPos, Quaternion.identity);
            var v = go.GetComponent<Visitor>();
            if (v) v.desiredItem = RandomItem();
            AudioManager.Cue(SfxId.SpiritArrive);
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
