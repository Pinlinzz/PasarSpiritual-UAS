using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// A single overlay mesh survives scene activation and intercepts pointer input.
public sealed class LeafCurtain : MaskableGraphic
{
    static LeafCurtain active;
    float progress;

    public static void LoadMarket() => Show(null);
    public static void RevealMarket(System.Action begin) => Show(begin);

    static void Show(System.Action begin)
    {
        if (active) return;
        var root = new GameObject("Canopy", typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(root);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        var panel = new GameObject("Leaves", typeof(RectTransform), typeof(CanvasRenderer));
        panel.transform.SetParent(root.transform, false);
        UIKit.Stretch((RectTransform)panel.transform);
        active = panel.AddComponent<LeafCurtain>();
        active.StartCoroutine(active.Play(begin));
    }

    IEnumerator Play(System.Action begin)
    {
        try
        {
            AudioManager.Cue(SfxId.Leaves);
            yield return Animate(0, 1, 1.05f);
            yield return null;
            if (begin == null)
            {
                Time.timeScale = 1f;
                yield return SceneManager.LoadSceneAsync(GameFlow.GameScene);
            }
            else begin();

            // Keep Start and the first HUD layout behind the closed canopy.
            yield return null;
            yield return null;
            AudioManager.Cue(SfxId.Leaves);
            yield return Animate(1, 0, 1.35f);
        }
        finally
        {
            if (this) Destroy(transform.parent.gameObject);
        }
    }

    IEnumerator Animate(float from, float to, float seconds)
    {
        for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, .05f) / seconds)
        {
            progress = Mathf.Lerp(from, to, t);
            SetVerticesDirty();
            yield return null;
        }
        progress = to;
        SetVerticesDirty();
    }

    static readonly Color32[] shades = {
        new Color32(9, 43, 47, 255), new Color32(12, 65, 62, 255),
        new Color32(18, 83, 71, 255), new Color32(10, 55, 54, 255)
    };

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect r = rectTransform.rect;
        if (progress <= 0 || r.height <= 0) return;
        // Opaque backing follows the leaf tips, sealing gaps on every aspect ratio.
        float seal = Mathf.SmoothStep(0, .51f, Mathf.InverseLerp(.35f, 1, progress));
        for (int side = -1; side <= 1; side += 2)
        {
            float y = r.center.y - side * r.height * .5f;
            Strip(mesh, new Vector2(r.xMin,y), new Vector2(r.xMax,y),
                Vector2.up * (side * r.height * seal), shades[0]);
        }

        // Cap at 30 columns to stay below the UI vertex limit even on ultrawide displays.
        float step = Mathf.Max(r.height * .21f, r.width / 30f);
        int count = Mathf.CeilToInt(r.width / step);
        for (int layer = 0; layer < 3; layer++)
        for (int side = -1; side <= 1; side += 2)
        for (int i = -2; i <= count + 2; i++)
        {
            int seed = (i + 3) * 7 + layer * 13 + side;
            float variation = Mathf.Sin(seed * 2.37f);
            float delay = .08f * layer + .065f * (1 + variation);
            float t = Mathf.SmoothStep(0, 1, (progress - delay) / .71f);
            if (t <= 0) continue;
            float length = r.height * (.72f - layer * .18f + variation * .062f);
            var stem = new Vector2(r.xMin + (i + layer * .41f) * step,
                r.center.y - side * (.5f * r.height + (1 - t) * length));
            var axis = new Vector2(side * (.29f + variation * .23f + .31f * (1-t)), side) * length;
            Leaf(mesh, stem, axis, step * (.69f + .09f * variation), shades[(i + 4 + layer * 2 + side) % shades.Length]);
        }
    }

    static void Leaf(VertexHelper mesh, Vector2 stem, Vector2 axis, float width, Color tint)
    {
        Vector2 normal = new Vector2(axis.y, -axis.x).normalized;
        Vector2 Spine(float t) => stem + axis * t + normal * (width * .41f * Mathf.Sin(Mathf.PI*t));
        float Radius(float t) => width * 4 * t * (1-t);
        Color shadow = tint * new Color(.63f,.73f,.8f,1);
        Color32 vein = new Color32(96, 160, 123, 85);
        for (int j = 0; j < 16; j++)
        {
            float a = j / 16f, b = (j+1) / 16f;
            Vector2 p = Spine(a), q = Spine(b);
            Vector2 left = normal * Radius(a), right = normal * Radius(b);
            Quad(mesh,p,q,q+right,p+left,tint);
            Quad(mesh,p-left,q-right,q,p,shadow);
            Strip(mesh,p,q,normal * (width * .017f * (1-a)),vein);
        }
        for (int j = 1; j <= 5; j++)
        {
            float a = j * .135f, b = a + .17f;
            for (int sign = -1; sign <= 1; sign += 2)
                Strip(mesh, Spine(a), Spine(b) + normal * (sign * Radius(b) * .86f),
                    axis.normalized * (width * .009f), new Color32(96, 160, 123, 45));
        }
    }

    static void Strip(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 offset, Color32 tint)
        => Quad(mesh,a,b,b+offset,a+offset,tint);

    static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
    {
        int n = mesh.currentVertCount;
        mesh.AddVert(a,tint,Vector2.zero);
        mesh.AddVert(b,tint,Vector2.zero);
        mesh.AddVert(c,tint,Vector2.zero);
        mesh.AddVert(d,tint,Vector2.zero);
        mesh.AddTriangle(n,n+1,n+2);
        mesh.AddTriangle(n,n+2,n+3);
    }
}
