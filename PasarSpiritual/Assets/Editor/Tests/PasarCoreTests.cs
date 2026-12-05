using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class PasarCoreTests
{
    [Test]
    public void BuildSettings_IncludesMainMenuFirst()
    {
        var scenes = EditorBuildSettings.scenes;
        Assert.GreaterOrEqual(scenes.Length, 2, "Build Settings must include at least MainMenu and GameplayDemo.");
        Assert.IsTrue(scenes[0].enabled, "Scene 0 (MainMenu) must be enabled.");
        Assert.AreEqual("Assets/Scenes/MainMenu.unity", scenes[0].path);
        Assert.IsTrue(scenes[1].enabled, "Scene 1 (GameplayDemo) must be enabled.");
        Assert.AreEqual("Assets/Scenes/GameplayDemo.unity", scenes[1].path);
    }

    [Test]
    public void GameplayDemo_HasNoDiagProbeComponent()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameplayDemo.unity", OpenSceneMode.Single);
        Assert.IsTrue(scene.IsValid());
        var probes = Object.FindObjectsByType<DiagProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(0, probes.Length, "DiagProbe must not remain attached in GameplayDemo.unity.");
    }

    [Test]
    public void HeroBlendModels_ExportedWithoutCameras()
    {
        string[] requiredModels =
        {
            "Assets/Models/Stand_Sesaji.fbx",
            "Assets/Models/Prop_Dupa_Stick.fbx",
            "Assets/Models/Lampion_Gantung.fbx",
            "Assets/Models/Path_Batu.fbx",
            "Assets/Models/Kolam_Air.fbx"
        };

        foreach (var path in requiredModels)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            Assert.IsNotNull(importer, $"Missing exported FBX model at {path}");
            Assert.IsFalse(importer.importCameras, $"{path} must have importCameras disabled.");
            Assert.IsFalse(importer.importLights, $"{path} must have importLights disabled.");
        }
    }

    [Test]
    public void CatalogPrefabs_HaveUnitScaleAndStandSesajiModel()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameplayDemo.unity", OpenSceneMode.Single);
        Assert.IsTrue(scene.IsValid());
        var placer = Object.FindFirstObjectByType<BuildingPlacer>();
        Assert.IsNotNull(placer, "BuildingPlacer not found in GameplayDemo.unity");

        bool foundStandSesaji = false;
        foreach (var def in placer.catalog)
        {
            Assert.IsNotNull(def.prefab, $"Catalog item '{def.label}' has null prefab.");
            Assert.AreEqual(1f, def.scale, 0.001f, $"Catalog item '{def.label}' should have normalized scale 1.0 (was {def.scale}).");
            Assert.AreEqual(Vector3.one, def.prefab.transform.localScale, $"Prefab '{def.prefab.name}' root scale must be (1,1,1).");
            Assert.IsNull(def.prefab.GetComponentInChildren<Camera>(true), $"Prefab '{def.prefab.name}' must not contain an embedded Camera.");
            if (def.label == "Stand Sesaji")
            {
                foundStandSesaji = true;
                StringAssert.Contains("Stand_Sesaji", def.prefab.name, "Stand Sesaji should use Stand_Sesaji model/prefab.");
            }
        }
        Assert.IsTrue(foundStandSesaji, "Stand Sesaji entry missing from catalog.");
    }

    [Test]
    public void AudioManager_LinearToDb_ClampsAndConvertsCorrectly()
    {
        Assert.AreEqual(-80f, AudioManager.LinearToDb(0f), 0.01f);
        Assert.AreEqual(0f, AudioManager.LinearToDb(1f), 0.01f);
        Assert.Less(AudioManager.LinearToDb(0.5f), 0f);
        Assert.Greater(AudioManager.LinearToDb(0.5f), -80f);
    }

    [Test]
    public void AudioManager_WrapTrackIndex_WrapsForwardAndBackward()
    {
        Assert.AreEqual(0, AudioManager.WrapTrackIndex(3, 3));
        Assert.AreEqual(2, AudioManager.WrapTrackIndex(-1, 3));
        Assert.AreEqual(1, AudioManager.WrapTrackIndex(1, 3));
        Assert.AreEqual(0, AudioManager.WrapTrackIndex(0, 0));
    }

    [Test]
    public void LanternPrefabs_HaveWarmPointLight()
    {
        string[] lanternPaths =
        {
            "Assets/Prefabs/Buildable_LampuJalan.prefab",
            "Assets/Prefabs/Buildable_LampionGantung.prefab"
        };
        foreach (var path in lanternPaths)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(prefab, $"Missing lantern prefab at {path}");
            var light = prefab.GetComponentInChildren<Light>(true);
            Assert.IsNotNull(light, $"{path} must have a warm PointLight.");
            Assert.AreEqual(LightType.Point, light.type, $"{path} Light must be Point.");
            Assert.GreaterOrEqual(light.range, 4f, $"{path} PointLight range must be >= 4.");
        }
    }
}
