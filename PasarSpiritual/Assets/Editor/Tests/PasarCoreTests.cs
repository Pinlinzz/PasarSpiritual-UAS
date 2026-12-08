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

    [Test]
    public void MarketState_AppealMultiplier_IncreasesWhenDecorationInRadius()
    {
        var go = new GameObject("MarketStateTest");
        var ms = go.AddComponent<MarketState>();
        var decGo = new GameObject("PendopoTest");
        var dec = decGo.AddComponent<Building>();
        dec.appealBonus = 15;
        dec.appealRadius = 3;

        float mult = ms.CalculateRewardMultiplier(new Vector2Int(2, 2), new[] { new System.Tuple<Building, Vector2Int>(dec, new Vector2Int(0, 1)) });
        Assert.AreEqual(1.15f, mult, 0.001f);

        Object.DestroyImmediate(decGo);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void MarketState_CloseMarket_PreventsMissedSalePenalty()
    {
        var go = new GameObject("MarketStateTest2");
        var ms = go.AddComponent<MarketState>();
        ms.SetMarketOpen(false);
        Assert.IsFalse(ms.IsOpen);
        Assert.IsFalse(ms.ShouldApplyMissedSalePenalty());

        ms.SetMarketOpen(true);
        Assert.IsTrue(ms.IsOpen);
        Assert.IsTrue(ms.ShouldApplyMissedSalePenalty());

        Object.DestroyImmediate(go);
    }

    [Test]
    public void ProductionBuilding_Upgrade_ScalesRewardAndCapsAtLevel3()
    {
        var go = new GameObject("StallUpgradeTest");
        var pb = go.AddComponent<ProductionBuilding>();
        pb.cost = 20;
        var cmGo = new GameObject("CMTest");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.Earn(100);

        Assert.AreEqual(1, pb.level);
        Assert.AreEqual(1.0f, pb.RewardMultiplier, 0.001f);
        Assert.IsTrue(pb.TryUpgrade(cm));
        Assert.AreEqual(2, pb.level);
        Assert.AreEqual(1.25f, pb.RewardMultiplier, 0.001f);

        Assert.IsTrue(pb.TryUpgrade(cm));
        Assert.AreEqual(3, pb.level);
        Assert.AreEqual(1.50f, pb.RewardMultiplier, 0.001f);
        Assert.IsFalse(pb.CanUpgrade);
        Assert.IsFalse(pb.TryUpgrade(cm));

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(cmGo);
    }

    [Test]
    public void StallUpgradeCardUI_TargetDestroyedOrSold_HidesWithoutException()
    {
        var cardGo = new GameObject("UpgradeCardTest");
        var card = cardGo.AddComponent<StallUpgradeCardUI>();
        var stallGo = new GameObject("StallTest");
        var pb = stallGo.AddComponent<ProductionBuilding>();

        card.Show(pb);
        Assert.IsTrue(card.IsVisible);
        card.OnBuildingRemoved(pb);
        Assert.IsFalse(card.IsVisible);

        Object.DestroyImmediate(stallGo);
        Object.DestroyImmediate(cardGo);
    }

    [Test]
    public void GridManager_SymmetricExpand_PreservesExistingBuildingWorldPosAndCellOf()
    {
        var gmGo = new GameObject("GMTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10;
        gm.gridHeight = 10;
        gm.maxWidth = 20;
        gm.maxHeight = 20;
        gm.InitForTest();

        var bGo = new GameObject("BuildingTest");
        var b = bGo.AddComponent<Building>();
        Vector3 beforeWorld = gm.GridToWorld(2, 2);
        gm.PlaceBuilding(b, 2, 2);

        Assert.IsTrue(gm.Expand(2));
        Assert.AreEqual(12, gm.gridWidth);
        Vector2Int newCell = gm.CellOf(b);
        Assert.AreEqual(new Vector2Int(3, 3), newCell);
        Assert.AreEqual(beforeWorld, gm.GridToWorld(newCell.x, newCell.y));

        Object.DestroyImmediate(bGo);
        Object.DestroyImmediate(gmGo);
    }

    [Test]
    public void GridPath_WeightedAStar_PrefersStonePathOverLongerGrass()
    {
        var gmGo = new GameObject("GMPathTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 6;
        gm.gridHeight = 6;
        gm.maxWidth = 6;
        gm.maxHeight = 6;
        gm.InitForTest();

        var pathGo = new GameObject("PathTile");
        var pathB = pathGo.AddComponent<Building>();
        pathB.isWalkablePath = true;
        for (int x = 0; x <= 4; x++) gm.PlaceBuilding(pathB, x, 2);

        var path = GridPath.FindPath(new Vector2Int(0, 2), new Vector2Int(4, 2));
        Assert.IsNotNull(path);
        Assert.AreEqual(4, path.Count);
        foreach (var step in path) Assert.AreEqual(2, step.y);

        Object.DestroyImmediate(pathGo);
        Object.DestroyImmediate(gmGo);
    }

    [Test]
    public void SaveManager_RoundTrip_PreservesEnergyMilestoneGridAndBuildings()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_test_save.json");
        var data = new PasarSaveData
        {
            gridWidth = 12,
            gridHeight = 12,
            energy = 145,
            reputation = 92,
            milestone = 2,
            served = 18
        };
        data.buildings.Add(new SavedBuilding { buildingId = "Stand Sesaji", cellX = 3, cellY = 4, yaw = 90f, level = 2 });

        Assert.IsTrue(SaveManager.Save(data, tmp));
        Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
        Assert.AreEqual(145, loaded.energy);
        Assert.AreEqual(2, loaded.milestone);
        Assert.AreEqual(12, loaded.gridWidth);
        Assert.AreEqual(1, loaded.buildings.Count);
        Assert.AreEqual("Stand Sesaji", loaded.buildings[0].buildingId);
        Assert.AreEqual(2, loaded.buildings[0].level);

        if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
    }

    [Test]
    public void SaveManager_CorruptOrMissingFile_ReturnsFalseWithoutThrowing()
    {
        Assert.IsFalse(SaveManager.TryLoad(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "nonexistent_pasar.json"), out _));

        string corrupt = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_corrupt.json");
        System.IO.File.WriteAllText(corrupt, "{bad json");
        Assert.IsFalse(SaveManager.TryLoad(corrupt, out _));
        System.IO.File.Delete(corrupt);
    }

    [Test]
    public void GridManager_AllowsLampOnStonePath()
    {
        var gmGo = new GameObject("GMPathLampTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 6;
        gm.gridHeight = 6;
        gm.maxWidth = 6;
        gm.maxHeight = 6;
        typeof(GridManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(gm, null);

        var pathGo = new GameObject("PathTile");
        var pathB = pathGo.AddComponent<Building>();
        pathB.isWalkablePath = true;
        gm.PlaceBuilding(pathB, 2, 2);

        Assert.IsTrue(gm.IsPath(2, 2));
        Assert.IsTrue(gm.CanPlace(2, 2, 1, 1), "Lamp/building should be placeable on stone path tile.");

        Object.DestroyImmediate(pathGo);
        Object.DestroyImmediate(gmGo);
    }

    [Test]
    public void SpiritSpeechBubble_ClickReward_RespectsCooldown()
    {
        var go = new GameObject("BubbleTest");
        var bubble = go.AddComponent<SpiritSpeechBubbleUI>();
        var cmGo = new GameObject("CMBubbleTest");
        var cm = cmGo.AddComponent<CurrencyManager>();
        int start = cm.Energy;

        Assert.IsTrue(bubble.TryGrantClickReward(cm, 10f));
        Assert.AreEqual(start + 2, cm.Energy);
        Assert.IsFalse(bubble.TryGrantClickReward(cm, 12f), "Should block reward during cooldown.");
        Assert.IsTrue(bubble.TryGrantClickReward(cm, 21f), "Should allow reward after cooldown.");

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(cmGo);
    }

    [Test]
    public void TimeOfDayController_CyclesPhasesAndRespectsLock()
    {
        var go = new GameObject("TimeTest");
        var tod = go.AddComponent<TimeOfDayController>();
        tod.SetPhase(DayPhase.Pagi);
        Assert.AreEqual(DayPhase.Pagi, tod.CurrentPhase);

        tod.NextPhase();
        Assert.AreEqual(DayPhase.Siang, tod.CurrentPhase);

        tod.ToggleLock();
        Assert.IsTrue(tod.IsLocked);
        tod.NextPhase();
        Assert.AreEqual(DayPhase.Siang, tod.CurrentPhase, "Locked TimeOfDayController must not advance.");

        Object.DestroyImmediate(go);
    }

    [Test]
    public void HudUI_CatalogFilter_MatchesCategoryAndSearch()
    {
        Assert.IsTrue(HudUI.MatchesCatalogFilter("Stand Sesaji", "Essential", "Semua", ""));
        Assert.IsTrue(HudUI.MatchesCatalogFilter("Stand Sesaji", "Essential", "Esensial", "sesaji"));
        Assert.IsFalse(HudUI.MatchesCatalogFilter("Stand Sesaji", "Essential", "Dekorasi", ""));
        Assert.IsFalse(HudUI.MatchesCatalogFilter("Lampu Jalan", "Dekoratif", "Dekorasi", "batik"));
    }

    [Test]
    public void TweenJuice_PopInCurve_StartsAtZeroAndEndsAtOne()
    {
        Assert.AreEqual(0f, TweenJuice.EvaluatePopIn(0f), 0.001f);
        Assert.Greater(TweenJuice.EvaluatePopIn(0.6f), 1.0f, "Pop-in should overshoot slightly before settling.");
        Assert.AreEqual(1f, TweenJuice.EvaluatePopIn(1f), 0.001f);
    }

    [Test]
    public void GridManager_CanPlaceBounds_AllowsFlushAdjacentPlacement()
    {
        var gmGo = new GameObject("GMBoundsTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10;
        gm.gridHeight = 10;
        gm.maxWidth = 20;
        gm.maxHeight = 20;
        typeof(GridManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(gm, null);

        var b1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b1.transform.position = new Vector3(0f, 0.5f, 0f);
        var comp1 = b1.AddComponent<Building>();
        comp1.placed = true;

        var candidate = new Bounds(new Vector3(1.0f, 0.5f, 0f), new Vector3(1.0f, 1.0f, 1.0f));
        Assert.IsTrue(gm.CanPlaceBounds(candidate), "Flush adjacent building should be allowed.");

        Object.DestroyImmediate(b1);
        Object.DestroyImmediate(gmGo);
    }

    [Test]
    public void LockedAreaFog_UpdatesBoundsOnExpand()
    {
        var gmGo = new GameObject("GMFogTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10;
        gm.gridHeight = 10;
        gm.maxWidth = 20;
        gm.maxHeight = 20;
        typeof(GridManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(gm, null);

        var fogGo = new GameObject("FogTest");
        var fog = fogGo.AddComponent<LockedAreaFog>();
        fog.RefreshFog();
        float northBefore = fog.GetCurtain(0).position.z;

        gm.Expand(2);
        fog.RefreshFog();
        float northAfter = fog.GetCurtain(0).position.z;
        Assert.Greater(northAfter, northBefore, "North fog curtain must move outward after Expand(2).");

        Object.DestroyImmediate(fogGo);
        Object.DestroyImmediate(gmGo);
    }

    [Test]
    public void CurrencyManager_AddXp_LevelsUpAndCarriesOverflow()
    {
        var go = new GameObject("CMXpTest");
        var cm = go.AddComponent<CurrencyManager>();
        Assert.AreEqual(1, cm.MarketLevel);
        Assert.AreEqual(50, cm.XpToNextLevel);

        cm.AddXp(65);
        Assert.AreEqual(2, cm.MarketLevel);
        Assert.AreEqual(15, cm.MarketXp);
        Assert.AreEqual(100, cm.XpToNextLevel);

        Object.DestroyImmediate(go);
    }

    [Test]
    public void BuildingPlacer_WaterCanalAndKolam_AreNotWalkablePaths()
    {
        Assert.IsTrue(BuildingPlacer.IsWalkablePathLabel("Path Batu"));
        Assert.IsTrue(BuildingPlacer.IsWalkablePathLabel("Wooden Bridge"));
        Assert.IsFalse(BuildingPlacer.IsWalkablePathLabel("Water Canal"));
        Assert.IsFalse(BuildingPlacer.IsWalkablePathLabel("Kolam Air"));
    }

    [Test]
    public void Visitor_MissedSale_DoesNotDeductReputationWhenMarketClosed()
    {
        var cmGo = new GameObject("CMClosedTest");
        var cm = cmGo.AddComponent<CurrencyManager>();
        typeof(CurrencyManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(cm, null);

        var msGo = new GameObject("MSClosedTest");
        var ms = msGo.AddComponent<MarketState>();
        typeof(MarketState).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(ms, null);
        ms.SetMarketOpen(false);

        var vGo = new GameObject("VisitorClosedTest");
        var v = vGo.AddComponent<Visitor>();
        int repBefore = cm.Reputation;
        v.MissedSale();
        Assert.AreEqual(repBefore, cm.Reputation, "Closed market must not deduct Reputation on MissedSale.");

        Object.DestroyImmediate(vGo);
        Object.DestroyImmediate(msGo);
        Object.DestroyImmediate(cmGo);
    }

    [Test]
    public void SaveManager_RoundTrip_PreservesMarketLevelXpAndWorldPos()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_test_v1b.json");
        var data = new PasarSaveData { energy = 88, marketLevel = 3, marketXp = 42 };
        data.buildings.Add(new SavedBuilding { buildingId = "Warung Dupa", posX = 2.25f, posZ = -1.75f, hasWorldPos = true, level = 2 });

        Assert.IsTrue(SaveManager.Save(data, tmp));
        Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
        Assert.AreEqual(3, loaded.marketLevel);
        Assert.AreEqual(42, loaded.marketXp);
        Assert.IsTrue(loaded.buildings[0].hasWorldPos);
        Assert.AreEqual(2.25f, loaded.buildings[0].posX, 0.001f);
        Assert.AreEqual(-1.75f, loaded.buildings[0].posZ, 0.001f);

        if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
    }

    [Test]
    public void AudioManager_ResourcesContainsAllSixSfxAndTwoBgm()
    {
        Assert.GreaterOrEqual(Resources.LoadAll<AudioClip>("Audio/BGM").Length, 2);
        string[] sfxNames = { "sfx_place", "sfx_sell", "sfx_purchase", "sfx_spirit_arrive", "sfx_upgrade", "sfx_ui_click" };
        foreach (var n in sfxNames)
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/SFX/" + n), "Missing Resources Audio/SFX/" + n);
    }

    [Test]
    public void Gate_NextGate_RotatesRoundRobinAcrossMultipleGates()
    {
        Gate.All.Clear();
        var g1Go = new GameObject("GateA"); var g1 = g1Go.AddComponent<Gate>();
        var g2Go = new GameObject("GateB"); var g2 = g2Go.AddComponent<Gate>();
        var g3Go = new GameObject("GateC"); var g3 = g3Go.AddComponent<Gate>();
        Gate.All.Add(g1); Gate.All.Add(g2); Gate.All.Add(g3);

        var seen = new System.Collections.Generic.HashSet<Gate>();
        for (int i = 0; i < 3; i++) seen.Add(Gate.NextGate());
        Assert.AreEqual(3, seen.Count, "Three consecutive NextGate() calls should visit all 3 gates.");

        Object.DestroyImmediate(g1Go);
        Object.DestroyImmediate(g2Go);
        Object.DestroyImmediate(g3Go);
        Gate.All.Clear();
    }

    [Test]
    public void Gate_TryGetSpawnPoint_FallsBackWhenForwardBlocked()
    {
        Gate.All.Clear();
        var gmGo = new GameObject("GMGateTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10; gm.gridHeight = 10; gm.maxWidth = 10; gm.maxHeight = 10;
        gm.InitForTest();

        var gGo = new GameObject("GateBlockedTest");
        gGo.transform.position = Vector3.zero;
        gGo.transform.rotation = Quaternion.identity; // forward = +Z
        var g = gGo.AddComponent<Gate>();
        Gate.All.Add(g);

        var blkGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        try
        {
            blkGo.transform.position = new Vector3(0f, 0.5f, 1.2f);
            var blk = blkGo.AddComponent<Building>();
            blk.buildingId = "Hut";
            blk.placed = true;

            Assert.IsTrue(Gate.TryGetSpawnPoint(out var spawnPos));
            Assert.Less(spawnPos.z, 0.5f, "SpawnPoint should fall back away from blocked +forward.");
        }
        finally
        {
            Object.DestroyImmediate(blkGo);
            Object.DestroyImmediate(gGo);
            Object.DestroyImmediate(gmGo);
            Gate.All.Clear();
        }
    }

    [Test]
    public void Gate_TryGetSpawnPoint_HandlesZeroOriginWithoutFalseFallback()
    {
        Gate.All.Clear();
        var gGo = new GameObject("GateZeroTest");
        gGo.transform.position = new Vector3(0f, 0f, -1.2f);
        gGo.transform.rotation = Quaternion.identity; // +forward * 1.2f == Vector3.zero
        var g = gGo.AddComponent<Gate>();
        Gate.All.Add(g);

        Assert.IsTrue(Gate.TryGetSpawnPoint(out var spawnPos));
        Assert.AreEqual(0f, spawnPos.x, 0.4f);

        Object.DestroyImmediate(gGo);
        Gate.All.Clear();
    }

    [Test]
    public void HudUI_MatchesSection_RoutesAllSixTabsIncludingNature()
    {
        var natureDef = new BuildingPlacer.Def { label = "Rumpun Bambu", kind = "Nature", unlockLevel = 2 };
        Assert.IsTrue(HudUI.MatchesSection(natureDef, "Nature"));
        Assert.IsFalse(HudUI.MatchesSection(natureDef, "Decor"));

        var bridgeDef = new BuildingPlacer.Def { label = "Jembatan Kayu Modular", kind = "Jalan" };
        Assert.IsTrue(HudUI.MatchesSection(bridgeDef, "Paths & Water"));

        var gateDef = new BuildingPlacer.Def { label = "Gerbang Suci", kind = "Essential", gate = true };
        Assert.IsTrue(HudUI.MatchesSection(gateDef, "Building"));

        var benchDef = new BuildingPlacer.Def { label = "Bangku Roh", kind = "Dekoratif" };
        Assert.IsTrue(HudUI.MatchesSection(benchDef, "Decor"));
    }

    [Test]
    public void BuildingPlacer_GetAppealBonus_AndWalkableBridge_WorkForLegacyAndNewItems()
    {
        Assert.IsTrue(BuildingPlacer.IsWalkablePathLabel("Jembatan Kayu Modular"));
        var legacy = new BuildingPlacer.Def { label = "Pendopo Agung", appealBonus = -1 };
        Assert.AreEqual(20, BuildingPlacer.GetAppealBonus(legacy));

        var custom = new BuildingPlacer.Def { label = "Pendopo Leluhur", appealBonus = 22 };
        Assert.AreEqual(22, BuildingPlacer.GetAppealBonus(custom));
    }

    [Test]
    public void SaveManager_SchemaV1_LoadsLegacyAndNewBuildingIds()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_test_phase3_compat.json");
        var data = new PasarSaveData { version = 1, energy = 120, marketLevel = 3 };
        data.buildings.Add(new SavedBuilding { buildingId = "Stand Sesaji", posX = -2f, posZ = -2f, hasWorldPos = true, level = 2 });
        data.buildings.Add(new SavedBuilding { buildingId = "Gerbang Suci", posX = 4f, posZ = -4f, hasWorldPos = true, level = 1 });

        Assert.IsTrue(SaveManager.Save(data, tmp));
        Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
        Assert.AreEqual(2, loaded.buildings.Count);
        Assert.AreEqual("Stand Sesaji", loaded.buildings[0].buildingId);
        Assert.AreEqual("Gerbang Suci", loaded.buildings[1].buildingId);

        if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
    }

    [Test]
    public void LivingWorld_AllSixPrefabs_ExistWithUnitScaleAndBehavior()
    {
        string preDir = "Assets/LivingWorld/Prefabs/";
        string[] creatures = { "NPC_Kitsune", "NPC_Kodama", "Fauna_Frog", "Fauna_Tanuki" };
        foreach (var n in creatures)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(preDir + n + ".prefab");
            Assert.IsNotNull(p, "Missing prefab " + n);
            Assert.AreEqual(Vector3.one, p.transform.localScale, n + " must have unit root scale.");
            Assert.IsNotNull(p.GetComponent<LivingWorldCreature>(), n + " must have LivingWorldCreature.");
        }

        string[] kois = { "Fauna_KoiFish_OrangeWhite", "Fauna_KoiFish_Golden" };
        foreach (var k in kois)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(preDir + k + ".prefab");
            Assert.IsNotNull(p, "Missing prefab " + k);
            Assert.AreEqual(Vector3.one, p.transform.localScale, k + " must have unit root scale.");
            Assert.IsNotNull(p.GetComponent<KoiSwimBehavior>(), k + " must have KoiSwimBehavior.");
        }
    }

    [Test]
    public void LivingWorld_KoiSwimBehavior_StaysWithinPondBounds()
    {
        var pondGo = new GameObject("PondHost");
        pondGo.transform.position = new Vector3(4f, 0f, -4f);
        var pondB = pondGo.AddComponent<Building>();
        pondB.buildingId = "Kolam Air";

        var koiGo = new GameObject("KoiTest");
        var swim = koiGo.AddComponent<KoiSwimBehavior>();
        swim.BindToWater(pondB, 0.68f, 0.03f);

        for (float a = 0f; a < 6.28f; a += 0.5f)
        {
            Vector3 p = swim.ComputeOrbitalPosition(a);
            float distXZ = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(pondGo.transform.position.x, pondGo.transform.position.z));
            Assert.LessOrEqual(distXZ, 0.70f, "Koi must stay within pond swim radius.");
        }

        Object.DestroyImmediate(koiGo);
        Object.DestroyImmediate(pondGo);
    }

    [Test]
    public void LivingWorld_Manager_RespectsPopulationCaps()
    {
        var gmGo = new GameObject("GMLWTest");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10; gm.gridHeight = 10; gm.maxWidth = 10; gm.maxHeight = 10;
        gm.InitForTest();

        var mgrGo = new GameObject("LWMgrTest");
        var mgr = mgrGo.AddComponent<LivingWorldManager>();
        mgr.kitsunePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LivingWorld/Prefabs/NPC_Kitsune.prefab");
        mgr.kodamaPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LivingWorld/Prefabs/NPC_Kodama.prefab");
        mgr.tanukiPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LivingWorld/Prefabs/Fauna_Tanuki.prefab");
        mgr.frogPrefab    = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LivingWorld/Prefabs/Fauna_Frog.prefab");
        mgr.maxKitsune = 1; mgr.maxKodama = 2; mgr.maxTanuki = 2; mgr.maxFrogs = 3;

        try
        {
            mgr.SpawnInitialLandPopulation();
            mgr.SpawnInitialLandPopulation(); // Second call must NOT exceed caps
            Assert.AreEqual(1, mgr.CountActiveKind(LivingWorldKind.Kitsune));
            Assert.AreEqual(2, mgr.CountActiveKind(LivingWorldKind.Kodama));
            Assert.AreEqual(2, mgr.CountActiveKind(LivingWorldKind.Tanuki));
            Assert.LessOrEqual(mgr.CountActiveKind(LivingWorldKind.Frog), 3);
        }
        finally
        {
            Object.DestroyImmediate(mgrGo);
            Object.DestroyImmediate(gmGo);
        }
    }

    [Test]
    public void CodexUI_RohNusantara_ContainsAllSixLivingWorldEntries()
    {
        Assert.AreEqual(6, CodexUI.LivingWorldEntries.Length);
        string[] expected = { "kitsune", "kodama", "koi_orange_white", "koi_golden", "frog", "tanuki" };
        for (int i = 0; i < expected.Length; i++)
            Assert.AreEqual(expected[i], CodexUI.LivingWorldEntries[i].id);
    }
}
