using UnityEngine;

// Kabut pembatas area terkunci di luar lahan aktif GridManager; otomatis mundur saat Expand()
public class LockedAreaFog : MonoBehaviour
{
    public Color fogColor = new Color(0.14f, 0.16f, 0.22f, 0.55f);
    public float curtainDepth = 30f;
    public float curtainHeight = 3.5f;

    readonly Transform[] curtains = new Transform[4];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoSpawn()
    {
        if (GridManager.Instance != null && FindFirstObjectByType<LockedAreaFog>() == null)
            new GameObject("LockedAreaFog").AddComponent<LockedAreaFog>();
    }

    void Start()
    {
        if (GridManager.Instance != null)
            GridManager.Instance.OnGridExpanded += RefreshFog;
        RefreshFog();
    }

    void OnDestroy()
    {
        if (GridManager.Instance != null)
            GridManager.Instance.OnGridExpanded -= RefreshFog;
    }

    public void RefreshFog()
    {
        if (GridManager.Instance == null) return;
        Bounds b = GridManager.Instance.ActiveWorldBounds();
        float w = b.size.x;
        float d = b.size.z;

        SetCurtain(0, "Fog_North", new Vector3(b.center.x, curtainHeight * 0.5f, b.max.z + curtainDepth * 0.5f), new Vector3(w + curtainDepth * 2f, curtainHeight, curtainDepth));
        SetCurtain(1, "Fog_South", new Vector3(b.center.x, curtainHeight * 0.5f, b.min.z - curtainDepth * 0.5f), new Vector3(w + curtainDepth * 2f, curtainHeight, curtainDepth));
        SetCurtain(2, "Fog_East", new Vector3(b.max.x + curtainDepth * 0.5f, curtainHeight * 0.5f, b.center.z), new Vector3(curtainDepth, curtainHeight, d));
        SetCurtain(3, "Fog_West", new Vector3(b.min.x - curtainDepth * 0.5f, curtainHeight * 0.5f, b.center.z), new Vector3(curtainDepth, curtainHeight, d));
    }

    void SetCurtain(int idx, string label, Vector3 pos, Vector3 scale)
    {
        if (curtains[idx] == null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = label;
            go.transform.SetParent(transform, false);
            var col = go.GetComponent<Collider>();
            if (col != null) DestroyImmediate(col);
            var mat = new Material(Shader.Find("Standard"));
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            mat.color = fogColor;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            curtains[idx] = go.transform;
        }
        curtains[idx].position = pos;
        curtains[idx].localScale = scale;
    }

    public Transform GetCurtain(int idx) => idx >= 0 && idx < 4 ? curtains[idx] : null;
}
