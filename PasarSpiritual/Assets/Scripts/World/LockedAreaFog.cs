using UnityEngine;

// Kabut pembatas area terkunci di luar lahan aktif GridManager; otomatis mundur saat Expand()
public class LockedAreaFog : MonoBehaviour
{
    public Color fogColor = new Color(0.72f, 0.82f, 0.96f, 0.32f);
    public float curtainDepth = 30f;
    public float curtainHeight = 3.0f;

    readonly Transform[] curtains = new Transform[4];
    LineRenderer borderLine;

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

        if (borderLine == null)
        {
            var lineGo = new GameObject("BoundaryLine");
            lineGo.transform.SetParent(transform, false);
            borderLine = lineGo.AddComponent<LineRenderer>();
            borderLine.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            borderLine.useWorldSpace = true;
            borderLine.loop = true;
            borderLine.positionCount = 4;
            borderLine.startWidth = borderLine.endWidth = 0.12f;
            borderLine.startColor = borderLine.endColor = new Color(0.85f, 0.92f, 1f, 0.7f);
        }
        borderLine.SetPosition(0, new Vector3(b.min.x, 0.08f, b.min.z));
        borderLine.SetPosition(1, new Vector3(b.max.x, 0.08f, b.min.z));
        borderLine.SetPosition(2, new Vector3(b.max.x, 0.08f, b.max.z));
        borderLine.SetPosition(3, new Vector3(b.min.x, 0.08f, b.max.z));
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
            var mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = fogColor;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            curtains[idx] = go.transform;
        }
        curtains[idx].position = pos;
        curtains[idx].localScale = scale;
    }

    public Transform GetCurtain(int idx) => idx >= 0 && idx < 4 ? curtains[idx] : null;
}
