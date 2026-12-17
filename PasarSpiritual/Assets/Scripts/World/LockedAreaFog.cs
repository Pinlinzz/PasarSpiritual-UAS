using UnityEngine;

// Kabut partikel lembut di luar area aktif GridManager; otomatis mundur saat Expand()
public class LockedAreaFog : MonoBehaviour
{
    public Color fogColor = new Color(0.75f, 0.84f, 0.96f, 0.28f);
    public float curtainDepth = 18f;

    readonly ParticleSystem[] emitters = new ParticleSystem[4];
    LineRenderer borderLine;
    Material mist;

    void OnEnable() => Camera.onPreCull += RequestDepth;
    void OnDisable() => Camera.onPreCull -= RequestDepth;

    static void RequestDepth(Camera camera)
    {
        if (camera.cameraType == CameraType.Game || camera.cameraType == CameraType.SceneView)
            camera.depthTextureMode |= DepthTextureMode.Depth;
    }

    void Start()
    {
        if (GridManager.Instance != null)
            GridManager.Instance.OnGridExpanded += RefreshFog;
        RefreshFog();
    }

    void OnDestroy()
    {
        if (mist) Destroy(mist);
        if (GridManager.Instance != null)
            GridManager.Instance.OnGridExpanded -= RefreshFog;
    }

    public void RefreshFog()
    {
        if (GridManager.Instance == null) return;
        Bounds b = GridManager.Instance.ActiveWorldBounds();
        float w = b.size.x;
        float d = b.size.z;

        SetEmitter(0, "Fog_North", new Vector3(b.center.x, 0.8f, b.max.z + curtainDepth * 0.5f), new Vector3(w + curtainDepth * 1.5f, 1.2f, curtainDepth));
        SetEmitter(1, "Fog_South", new Vector3(b.center.x, 0.8f, b.min.z - curtainDepth * 0.5f), new Vector3(w + curtainDepth * 1.5f, 1.2f, curtainDepth));
        SetEmitter(2, "Fog_East", new Vector3(b.max.x + curtainDepth * 0.5f, 0.8f, b.center.z), new Vector3(curtainDepth, 1.2f, d));
        SetEmitter(3, "Fog_West", new Vector3(b.min.x - curtainDepth * 0.5f, 0.8f, b.center.z), new Vector3(curtainDepth, 1.2f, d));

        if (borderLine == null)
        {
            var lineGo = new GameObject("BoundaryLine");
            lineGo.transform.SetParent(transform, false);
            borderLine = lineGo.AddComponent<LineRenderer>();
            borderLine.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            borderLine.useWorldSpace = true;
            borderLine.loop = true;
            borderLine.positionCount = 4;
            borderLine.startWidth = borderLine.endWidth = 0.08f;
            borderLine.startColor = borderLine.endColor = new Color(0.85f, 0.92f, 1f, 0.55f);
        }
        borderLine.SetPosition(0, new Vector3(b.min.x, 0.06f, b.min.z));
        borderLine.SetPosition(1, new Vector3(b.max.x, 0.06f, b.min.z));
        borderLine.SetPosition(2, new Vector3(b.max.x, 0.06f, b.max.z));
        borderLine.SetPosition(3, new Vector3(b.min.x, 0.06f, b.max.z));
    }

    void SetEmitter(int idx, string label, Vector3 pos, Vector3 boxSize)
    {
        if (emitters[idx] == null)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.maxParticles = 60;
            main.startLifetime = 4.5f;
            main.startSpeed = 0.15f;
            main.startSize = new ParticleSystem.MinMaxCurve(3.5f, 6.0f);
            main.startColor = fogColor;

            var emission = ps.emission;
            emission.rateOverTime = 12f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (!mist) mist = new Material(Resources.Load<Shader>("MarketMist"));
            renderer.sharedMaterial = mist;
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(gradient.colorKeys, new[] {
                new GradientAlphaKey(0,0), new GradientAlphaKey(1,.22f),
                new GradientAlphaKey(1,.7f), new GradientAlphaKey(0,1) });
            fade.color = gradient;

            emitters[idx] = ps;
        }
        emitters[idx].transform.position = pos;
        var sh = emitters[idx].shape;
        sh.scale = boxSize;
    }

    public Transform GetCurtain(int idx) => idx >= 0 && idx < 4 && emitters[idx] != null ? emitters[idx].transform : null;
}
