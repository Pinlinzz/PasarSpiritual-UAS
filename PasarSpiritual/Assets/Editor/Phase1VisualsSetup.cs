using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Phase1VisualsSetup
{
    [MenuItem("PasarSpiritual/Apply Phase 1 Visuals (Lanterns + VFX + Fog)")]
    public static void ApplyAll()
    {
        SetupLanternPrefab("Assets/Prefabs/Buildable_LampuJalan.prefab", new Vector3(0f, 1.8f, 0f));
        SetupLanternPrefab("Assets/Prefabs/Buildable_LampionGantung.prefab", new Vector3(0f, 1.4f, 0f));

        System.IO.Directory.CreateDirectory("Assets/Prefabs/VFX");
        CreateVfxPrefab("Assets/Prefabs/VFX/VFX_IncenseSmoke.prefab", new Color(0.85f, 0.85f, 0.9f, 0.35f), true, 16, 0.35f);
        CreateVfxPrefab("Assets/Prefabs/VFX/VFX_PurchaseSparkle.prefab", new Color(1f, 0.84f, 0.35f, 0.9f), false, 20, 1.2f);
        CreateVfxPrefab("Assets/Prefabs/VFX/VFX_BuildDust.prefab", new Color(0.75f, 0.68f, 0.58f, 0.5f), false, 18, 0.9f);
        CreateVfxPrefab("Assets/Prefabs/VFX/VFX_SpiritAura.prefab", new Color(0.45f, 0.92f, 1f, 0.45f), true, 14, 0.4f);
        CreateVfxPrefab("Assets/Prefabs/VFX/VFX_Fireworks.prefab", new Color(1f, 0.62f, 0.28f, 0.95f), false, 45, 5.5f);

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameplayDemo.unity", OpenSceneMode.Single);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.16f, 0.14f, 0.22f, 1f);
        RenderSettings.fogDensity = 0.008f;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[Phase1VisualsSetup] Applied lantern PointLights, 4 VFX prefabs, and dusk fog.");
    }

    static void SetupLanternPrefab(string path, Vector3 localPos)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        if (root == null) return;
        var light = root.GetComponentInChildren<Light>(true);
        if (light == null)
        {
            var go = new GameObject("LanternLight");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            light = go.AddComponent<Light>();
        }
        light.type = LightType.Point;
        light.color = new Color(1f, 0.686f, 0.333f, 1f); // #FFAF55
        light.intensity = 2.2f;
        light.range = 6.5f;
        light.shadows = LightShadows.None;

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void CreateVfxPrefab(string path, Color color, bool looping, int maxParticles, float speed)
    {
        var go = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = looping;
        main.maxParticles = maxParticles;
        main.startSpeed = speed;
        main.startSize = 0.22f;
        main.startLifetime = looping ? 2.2f : 0.7f;
        main.startColor = color;
        main.playOnAwake = looping;

        var emission = ps.emission;
        emission.rateOverTime = looping ? 6f : 0f;
        if (!looping)
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)maxParticles) });

        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }
}
