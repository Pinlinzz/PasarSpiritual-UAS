using UnityEngine;

// Menyiapkan dunia saat scene dibuka: daftar aset liar + gerbang candi.
public class PasarWorld : MonoBehaviour
{
    void Awake()
    {
        var terrain = GameObject.Find("Terrain_Custom");
        if (terrain != null)
        {
            int n = TerrainProp.Setup(terrain.transform);
            Debug.Log("[Dunia] aset liar terdaftar: " + n);
        }

        // semua objek candi jadi gerbang (yang gratis di awal maupun yang dibeli player)
        foreach (var t in FindObjectsOfType<Transform>())
        {
            if (!t.name.ToLowerInvariant().Contains("candi")) continue;
            if (t.GetComponent<Gate>() != null) continue;
            t.gameObject.AddComponent<Gate>();
        }
    }

    public static void RegisterGate(GameObject go)
    {
        if (go != null && go.GetComponent<Gate>() == null) go.AddComponent<Gate>();
    }
}
