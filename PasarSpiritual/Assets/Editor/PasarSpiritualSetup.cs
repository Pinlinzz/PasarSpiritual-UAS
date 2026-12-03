using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// One-shot bootstrap: fixes the MCP transport (HTTP -> stdio so the Unity bridge
// on :6400 actually starts) and builds the GridTest scene end to end.
//
// MCP types are resolved by reflection on purpose: this file must never fail to
// compile because the MCP package moved an API. If anything is missing, the
// scene build below still works.
public static class PasarSpiritualSetup
{
    const string ScenePath = "Assets/Scenes/GridTest.unity";
    const string MCPAsm = "MCPForUnity.Editor";
    const string HttpPrefKey = "MCPForUnity.UseHttpTransport";

    [MenuItem("Tools/Pasar Spiritual/Setup Bridge + Scene", priority = 0)]
    public static void SetupAll()
    {
        FixTransport();
        BuildScene();
    }

    // Zero-click path: Unity runs this right after the post-compile domain reload.
    // Marker-guarded so the scene is only built once, never on every reload.
    [InitializeOnLoadMethod]
    static void AutoRunOnce()
    {
        string marker = Path.Combine(Application.dataPath, "../Library/PasarSpiritual.setup-done");
        if (File.Exists(marker)) return;
        EditorApplication.delayCall += () =>
        {
            try
            {
                SetupAll();
                File.WriteAllText(marker, DateTime.UtcNow.ToString("o"));
            }
            catch (Exception e)
            {
                Debug.LogError($"[PasarSpiritual] Auto-setup failed: {e}");
            }
        };
    }

    [MenuItem("Tools/Pasar Spiritual/1. Fix Transport (HTTP -> Stdio)", priority = 20)]
    public static void FixTransport()
    {
        // ShouldAutoStartBridge() returns !UseHttpTransport, so the setup wizard's
        // HTTP choice is exactly why port 6400 stays closed. Persist the pref (survives
        // domain reload) and flip the live cache so the current session agrees.
        EditorPrefs.SetBool(HttpPrefKey, false);
        InvokeStatic("MCPForUnity.Editor.Services.EditorConfigurationCache", "Instance");
        InvokeInstance("MCPForUnity.Editor.Services.EditorConfigurationCache", "Instance", "SetUseHttpTransport", false);
        InvokeStatic("MCPForUnity.Editor.Services.Transport.Transports.StdioBridgeHost", "StartAutoConnect");

        string port = ReadProp("MCPForUnity.Editor.Services.Transport.Transports.StdioBridgeHost", null, "GetCurrentPort");
        string running = ReadProp("MCPForUnity.Editor.Services.Transport.Transports.StdioBridgeHost", null, "IsRunning");
        Debug.Log($"[PasarSpiritual] Bridge running={running} port={port} (transport now stdio).");
    }

    [MenuItem("Tools/Pasar Spiritual/2. Build GridTest Scene", priority = 21)]
    public static void BuildScene()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Materials");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Ground: grid spans 0..18 on x/z (tileSize 2, 10x10), plus a 1-unit skirt.
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(9f, 0f, 9f);
        ground.transform.localScale = new Vector3(2f, 1f, 2f);

        var gmGo = new GameObject("GridManager");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10;
        gm.gridHeight = 10;
        gm.tileSize = 2f;

        Material validMat = MakeMaterial("ValidMat", new Color(0.20f, 0.85f, 0.30f));
        Material invalidMat = MakeMaterial("InvalidMat", new Color(0.95f, 0.20f, 0.20f));

        // Building root carries the Building data; the cube child sits ON the ground
        // (root is placed at y=0 by BuildingPlacer, so the mesh needs the +0.5 offset).
        var root = new GameObject("TestBuilding");
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.SetParent(root.transform, false);
        cube.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        cube.transform.localScale = new Vector3(1.8f, 1f, 1.8f);

        var building = root.AddComponent<Building>();
        building.sizeX = 1;
        building.sizeY = 1;
        building.cost = 10;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/TestBuilding.prefab");
        UnityEngine.Object.DestroyImmediate(root);

        var placerGo = new GameObject("BuildingPlacer");
        var placer = placerGo.AddComponent<BuildingPlacer>();
        var def = new BuildingPlacer.Def();
        def.label = "Test Building";
        def.prefab = prefab;
        def.cost = 10;
        def.scale = 1f;
        placer.catalog = new[] { def };

        // Camera: 60 deg down, framed on the grid centre (9,0,9).
        var cam = UnityEngine.Object.FindAnyObjectByType<Camera>();
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(9f, 20f, -2.5f);
        cam.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[PasarSpiritual] Built {ScenePath} — press Play, hover the ground, click to place.");
    }

    // ---- reflection helpers (MCP package, optional) ----
    static Type Find(string typeName)
    {
        var t = Type.GetType($"{typeName}, {MCPAsm}");
        if (t != null) return t;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            if ((t = asm.GetType(typeName)) != null) return t;
        return null;
    }

    static object Instance(string typeName)
    {
        var t = Find(typeName);
        return t?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
    }

    static void InvokeStatic(string typeName, string method, params object[] args)
    {
        try { Find(typeName)?.GetMethod(method, BindingFlags.Public | BindingFlags.Static)?.Invoke(null, args); }
        catch (Exception e) { Debug.LogWarning($"[PasarSpiritual] {typeName}.{method} failed: {e.GetBaseException().Message}"); }
    }

    static void InvokeInstance(string typeName, string instanceProp, string method, params object[] args)
    {
        try
        {
            var obj = Find(typeName)?.GetProperty(instanceProp, BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            obj?.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.Instance)?.Invoke(obj, args);
        }
        catch (Exception e) { Debug.LogWarning($"[PasarSpiritual] {typeName}.{method} failed: {e.GetBaseException().Message}"); }
    }

    static string ReadProp(string typeName, object _, string prop)
    {
        try { return Find(typeName)?.GetProperty(prop, BindingFlags.Public | BindingFlags.Static)?.GetValue(null)?.ToString() ?? "?"; }
        catch { return "?"; }
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", System.IO.Path.GetFileName(path));
    }

    static Material MakeMaterial(string name, Color color)
    {
        // Built-in RP project -> Standard. URP fallback in case the pipeline changes.
        Shader shader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit");
        var mat = new Material(shader) { color = color, name = name };
        string path = $"Assets/Materials/{name}.mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mat, path);
        return AssetDatabase.LoadAssetAtPath<Material>(path);
    }
}
