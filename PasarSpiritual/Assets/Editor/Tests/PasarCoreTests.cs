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
        int start = cm.Coins;

        Assert.IsTrue(bubble.TryGrantClickReward(cm, 10f));
        Assert.AreEqual(start + 2, cm.Coins);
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
    public void AudioManager_ResourcesContainsAllSfxAndTwoBgm()
    {
        Assert.GreaterOrEqual(Resources.LoadAll<AudioClip>("Audio/BGM").Length, 2);
        string[] sfxNames = { "sfx_place", "sfx_sell", "sfx_purchase", "sfx_spirit_arrive", "sfx_upgrade", "sfx_ui_click",
            "sfx_leaves", "sfx_page", "sfx_save", "sfx_quest", "sfx_warning", "sfx_win", "sfx_loss" };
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

    [Test]
    public void GameplayEvents_MarketToggleAndGridSilent_PreventDuplicateAndLoadTriggers()
    {
        GameplayEvents.ClearAll();
        var msGo = new GameObject("MS");
        var ms = msGo.AddComponent<MarketState>();
        var gmGo = new GameObject("GM");
        var gm = gmGo.AddComponent<GridManager>();
        gm.InitForTest();

        int opened = 0, closed = 0, expanded = 0;
        GameplayEvents.OnMarketOpened += () => opened++;
        GameplayEvents.OnMarketClosed += () => closed++;
        GameplayEvents.OnAreaExpanded += (w, h) => expanded++;

        try
        {
            ms.SetMarketOpen(true); // already true -> must NOT emit
            ms.SetMarketOpen(false);
            ms.SetMarketOpen(false); // duplicate -> must NOT emit
            ms.SetMarketOpen(true);

            gm.Expand(2, silent: true); // save restore -> must NOT emit
            gm.Expand(2, silent: false);

            Assert.AreEqual(1, opened);
            Assert.AreEqual(1, closed);
            Assert.AreEqual(1, expanded);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(msGo);
            Object.DestroyImmediate(gmGo);
        }
    }

    [Test]
    public void QuestManager_Lifecycle_TracksEventsAndPreventsDoubleReward()
    {
        GameplayEvents.ClearAll();
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();
        var qmGo = new GameObject("QM");
        var qm = qmGo.AddComponent<QuestManager>();

        var q1 = ScriptableObject.CreateInstance<QuestData>();
        q1.questId = "q_test_1";
        q1.rewardEnergy = 20;
        q1.objectives = new[]
        {
            new QuestObjectiveData { objectiveId = "o1", type = QuestObjectiveType.PlaceBuilding, targetKey = "Stand Sesaji", targetCount = 1 },
            new QuestObjectiveData { objectiveId = "o2", type = QuestObjectiveType.ServeVisitor, targetKey = "", targetCount = 2 }
        };

        var q2 = ScriptableObject.CreateInstance<QuestData>();
        q2.questId = "q_test_2";
        q2.prerequisiteQuestIds = new[] { "q_test_1" };
        q2.objectives = new[] { new QuestObjectiveData { objectiveId = "o3", type = QuestObjectiveType.OpenMarket, targetCount = 1 } };

        try
        {
            qm.Initialize(new[] { q1, q2 });
            Assert.AreEqual(QuestStatus.Available, qm.GetState("q_test_1").status);
            Assert.AreEqual(QuestStatus.Locked, qm.GetState("q_test_2").status);

            Assert.IsTrue(qm.StartQuest("q_test_1"));
            GameplayEvents.EmitBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");
            GameplayEvents.EmitVisitorServed("Sesaji Bunga", ItemType.Sesaji, 5, 1);
            GameplayEvents.EmitVisitorServed("Sesaji Bunga", ItemType.Sesaji, 5, 2);

            Assert.AreEqual(QuestStatus.ReadyToClaim, qm.GetState("q_test_1").status);
            int beforeEnergy = cm.Coins;
            Assert.IsTrue(qm.ClaimReward("q_test_1", cm));
            Assert.IsFalse(qm.ClaimReward("q_test_1", cm)); // double-claim blocked
            Assert.AreEqual(beforeEnergy + 20, cm.Coins);
            Assert.AreEqual(QuestStatus.Completed, qm.GetState("q_test_1").status);
            Assert.AreEqual(QuestStatus.Available, qm.GetState("q_test_2").status);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(q1);
            Object.DestroyImmediate(q2);
            Object.DestroyImmediate(qmGo);
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void QuestManager_RetroactiveThreshold_PreventsSoftLock()
    {
        GameplayEvents.ClearAll();
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.AddXp(60); // MarketLevel -> 2 before quest starts

        var qmGo = new GameObject("QM");
        var qm = qmGo.AddComponent<QuestManager>();
        var q = ScriptableObject.CreateInstance<QuestData>();
        q.questId = "q_retro_lv2";
        q.objectives = new[] { new QuestObjectiveData { objectiveId = "o_lv2", type = QuestObjectiveType.ReachMarketLevel, targetCount = 2 } };

        try
        {
            qm.BindSystems(cm, null);
            qm.Initialize(new[] { q });
            qm.StartQuest("q_retro_lv2");
            Assert.AreEqual(QuestStatus.ReadyToClaim, qm.GetState("q_retro_lv2").status);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(q);
            Object.DestroyImmediate(qmGo);
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void QuestManager_ExportAndImportState_PreservesProgress()
    {
        GameplayEvents.ClearAll();
        var qmGo = new GameObject("QM");
        var qm = qmGo.AddComponent<QuestManager>();
        var q = ScriptableObject.CreateInstance<QuestData>();
        q.questId = "q_save_test";
        q.objectives = new[] { new QuestObjectiveData { objectiveId = "o1", type = QuestObjectiveType.ServeVisitor, targetCount = 3 } };

        try
        {
            qm.Initialize(new[] { q });
            qm.StartQuest("q_save_test");
            GameplayEvents.EmitVisitorServed("Dupa", ItemType.Dupa, 6, 1);
            var snap = qm.ExportState();

            qm.Initialize(new[] { q });
            Assert.AreEqual(0, qm.GetState("q_save_test").counts[0]);
            qm.ImportState(snap);
            Assert.AreEqual(QuestStatus.Active, qm.GetState("q_save_test").status);
            Assert.AreEqual(1, qm.GetState("q_save_test").counts[0]);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(q);
            Object.DestroyImmediate(qmGo);
        }
    }

    [Test]
    public void StoryManager_ChapterProgression_UnlocksAndCompletesInOrder()
    {
        GameplayEvents.ClearAll();
        var qmGo = new GameObject("QM");
        var qm = qmGo.AddComponent<QuestManager>();
        var smGo = new GameObject("SM");
        var sm = smGo.AddComponent<StoryManager>();

        var q0 = ScriptableObject.CreateInstance<QuestData>();
        q0.questId = "q_p0";
        q0.autoClaimOnComplete = true;
        q0.objectives = new[] { new QuestObjectiveData { objectiveId = "o0", type = QuestObjectiveType.PlaceBuilding, targetCount = 1 } };

        var q1 = ScriptableObject.CreateInstance<QuestData>();
        q1.questId = "q_c1";
        q1.autoClaimOnComplete = true;
        q1.objectives = new[] { new QuestObjectiveData { objectiveId = "o1", type = QuestObjectiveType.ServeVisitor, targetCount = 1 } };

        var ch0 = ScriptableObject.CreateInstance<StoryChapterData>();
        ch0.chapterId = "prologue";
        ch0.requiredQuestIds = new[] { "q_p0" };
        ch0.storyMilestoneId = "lantern_awakened";

        var ch1 = ScriptableObject.CreateInstance<StoryChapterData>();
        ch1.chapterId = "ch01";
        ch1.prerequisiteChapterId = "prologue";
        ch1.requiredQuestIds = new[] { "q_c1" };
        ch1.storyMilestoneId = "market_rekindled";

        try
        {
            qm.Initialize(new[] { q0, q1 });
            sm.Initialize(new[] { ch0, ch1 }, qm);

            Assert.AreEqual(ChapterStatus.Active, sm.GetChapterStatus("prologue"));
            Assert.AreEqual(ChapterStatus.Locked, sm.GetChapterStatus("ch01"));

            qm.StartQuest("q_p0");
            GameplayEvents.EmitBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");

            Assert.AreEqual(ChapterStatus.Completed, sm.GetChapterStatus("prologue"));
            Assert.IsTrue(sm.HasMilestone("lantern_awakened"));
            Assert.AreEqual(ChapterStatus.Active, sm.GetChapterStatus("ch01"));

            qm.StartQuest("q_c1");
            GameplayEvents.EmitVisitorServed("Sesaji Bunga", ItemType.Sesaji, 5, 1);

            Assert.AreEqual(ChapterStatus.Completed, sm.GetChapterStatus("ch01"));
            Assert.IsTrue(sm.StoryCompleted);

            var snap = sm.ExportState();
            sm.Initialize(new[] { ch0, ch1 }, qm);
            sm.ImportState(snap);
            Assert.AreEqual(ChapterStatus.Completed, sm.GetChapterStatus("ch01"));
            Assert.IsTrue(sm.HasMilestone("market_rekindled"));
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(q0);
            Object.DestroyImmediate(q1);
            Object.DestroyImmediate(ch0);
            Object.DestroyImmediate(ch1);
            Object.DestroyImmediate(smGo);
            Object.DestroyImmediate(qmGo);
        }
    }

    [Test]
    public void TheLastLanternCampaign_BuildsSixChaptersAndSixQuests()
    {
        TheLastLanternCampaign.BuildDefaultCampaign(out var chapters, out var quests);
        try
        {
            Assert.AreEqual(6, chapters.Length, "Expected Prologue + Chapters 1..5.");
            Assert.AreEqual(6, quests.Length, "Expected 6 main story quests.");
            Assert.AreEqual("ch_prologue", chapters[0].chapterId);
            Assert.AreEqual("ch_5", chapters[5].chapterId);
            Assert.AreEqual("q_prolog_1", quests[0].questId);
            Assert.AreEqual("q_ch5_1", quests[5].questId);
        }
        finally
        {
            foreach (var c in chapters) if (c != null) Object.DestroyImmediate(c);
            foreach (var q in quests) if (q != null) Object.DestroyImmediate(q);
        }
    }

    [Test]
    public void TheLastLanternCampaign_AutoActivatesPrologueQuestAndAdvancesThroughChapter1()
    {
        GameplayEvents.ClearAll();
        var go = new GameObject("CampaignTest");
        var qm = go.AddComponent<QuestManager>();
        var sm = go.AddComponent<StoryManager>();
        var camp = go.AddComponent<TheLastLanternCampaign>();

        try
        {
            camp.EnsureInitialized();
            Assert.AreEqual("ch_prologue", sm.CurrentChapterId);
            Assert.AreEqual(QuestStatus.Active, qm.GetState("q_prolog_1").status);

            GameplayEvents.EmitBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");
            GameplayEvents.EmitMarketOpened();
            Assert.AreEqual(QuestStatus.ReadyToClaim, qm.GetState("q_prolog_1").status);

            Assert.IsTrue(qm.ClaimReward("q_prolog_1"));
            Assert.AreEqual(ChapterStatus.Completed, sm.GetChapterStatus("ch_prologue"));
            Assert.AreEqual("ch_1", sm.CurrentChapterId);
            Assert.AreEqual(QuestStatus.Active, qm.GetState("q_ch1_1").status);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void StoryDialogueUI_FormatSpeaker_ReturnsExpectedIndonesianNames()
    {
        Assert.AreEqual("Kitsune — Penjaga Lentera", StoryDialogueUI.FormatSpeaker("kitsune"));
        Assert.AreEqual("Kodama — Penjaga Lembah", StoryDialogueUI.FormatSpeaker("kodama"));
        Assert.AreEqual("Roh Leluhur", StoryDialogueUI.FormatSpeaker("roh_leluhur"));
        Assert.AreEqual("Roh Pedagang", StoryDialogueUI.FormatSpeaker("roh_pedagang"));
    }

    [Test]
    public void TheLastLanternCampaign_HasBackstoryPages_AndCodexHasLoreTab()
    {
        Assert.AreEqual(3, TheLastLanternCampaign.StoryBackstoryPages.Length);
        Assert.AreEqual(4, CodexUI.Tabs.Length);
        Assert.AreEqual("Latar Cerita", CodexUI.Tabs[3]);
    }

    [Test]
    public void TheLastLanternCampaign_ProgressionReward_UnlocksRumpunBambu()
    {
        GameplayEvents.ClearAll();
        var go = new GameObject("CampaignUnlockTest");
        var qm = go.AddComponent<QuestManager>();
        var sm = go.AddComponent<StoryManager>();
        var camp = go.AddComponent<TheLastLanternCampaign>();
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();

        try
        {
            camp.EnsureInitialized();
            Assert.IsTrue(qm.IsCatalogItemLockedByQuest("Rumpun Bambu", out _));
            Assert.IsFalse(qm.IsCatalogUnlockedByQuest("Rumpun Bambu"));

            GameplayEvents.EmitBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");
            GameplayEvents.EmitMarketOpened();
            Assert.IsTrue(qm.ClaimReward("q_prolog_1", cm));
            Assert.IsTrue(qm.IsCatalogUnlockedByQuest("Rumpun Bambu"));
            Assert.IsFalse(qm.IsCatalogItemLockedByQuest("Rumpun Bambu", out _));
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void StoryManager_ReadStatus_TracksUnreadAndMarkChapterRead()
    {
        GameplayEvents.ClearAll();
        var go = new GameObject("StoryReadTest");
        var qm = go.AddComponent<QuestManager>();
        var sm = go.AddComponent<StoryManager>();
        var camp = go.AddComponent<TheLastLanternCampaign>();

        try
        {
            camp.EnsureInitialized();
            Assert.IsTrue(sm.HasUnreadUnlockedChapter());
            Assert.IsFalse(sm.IsChapterRead("ch_prologue"));

            sm.MarkChapterRead("ch_prologue");
            Assert.IsTrue(sm.IsChapterRead("ch_prologue"));
            Assert.IsFalse(sm.HasUnreadUnlockedChapter());

            var snap = sm.ExportState();
            sm.ImportState(snap);
            Assert.IsTrue(sm.IsChapterRead("ch_prologue"));
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void MemoryFragmentManager_DiscoversFromEvents_AndPreservesState()
    {
        GameplayEvents.ClearAll();
        var go = new GameObject("MemTest");
        var mm = go.AddComponent<MemoryFragmentManager>();

        try
        {
            mm.EnsureInitialized();
            Assert.AreEqual(5, mm.TotalCount);
            Assert.AreEqual(0, mm.DiscoveredCount);

            GameplayEvents.EmitBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");
            GameplayEvents.EmitSpiritInteracted("Kitsune");
            Assert.AreEqual(2, mm.DiscoveredCount);
            Assert.IsTrue(mm.IsDiscovered("mem_01_first_lantern"));
            Assert.IsTrue(mm.IsDiscovered("mem_02_kitsune_vow"));

            var exported = mm.ExportDiscoveredIds();
            mm.ImportDiscoveredIds(new System.Collections.Generic.List<string>());
            Assert.AreEqual(0, mm.DiscoveredCount);
            mm.ImportDiscoveredIds(exported);
            Assert.AreEqual(2, mm.DiscoveredCount);
        }
        finally
        {
            GameplayEvents.ClearAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TheLastLanternCampaign_AllSixChaptersHaveMultiPageNarrative()
    {
        TheLastLanternCampaign.BuildDefaultCampaign(out var chapters, out var quests);
        try
        {
            Assert.AreEqual(6, chapters.Length);
            foreach (var ch in chapters)
                Assert.GreaterOrEqual(ch.pages.Length, 2, $"Chapter {ch.chapterId} should have >= 2 pages.");
        }
        finally
        {
            foreach (var c in chapters) if (c != null) Object.DestroyImmediate(c);
            foreach (var q in quests) if (q != null) Object.DestroyImmediate(q);
        }
    }

    [Test]
    public void RohPrefabs_ExistAndHaveVisitorComponent()
    {
        var pL = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/NPC_Roh_Leluhur.prefab");
        var pP = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/NPC_Roh_Pedagang.prefab");
        Assert.IsNotNull(pL);
        Assert.IsNotNull(pP);
        Assert.IsNotNull(pL.GetComponent<Visitor>());
        Assert.IsNotNull(pP.GetComponent<Visitor>());
    }

    [Test]
    public void TimeOfDayController_NormalizedTime_MapsPhasesAndWrapsCleanly()
    {
        Assert.AreEqual(DayPhase.Pagi, TimeOfDayController.PhaseForTime(0.00f));
        Assert.AreEqual(DayPhase.Siang, TimeOfDayController.PhaseForTime(0.25f));
        Assert.AreEqual(DayPhase.Senja, TimeOfDayController.PhaseForTime(0.50f));
        Assert.AreEqual(DayPhase.Malam, TimeOfDayController.PhaseForTime(0.75f));
        Assert.AreEqual(DayPhase.Pagi, TimeOfDayController.PhaseForTime(1.00f));

        var go = new GameObject("TODTest");
        var tod = go.AddComponent<TimeOfDayController>();
        try
        {
            tod.SetNormalizedTime(0.95f);
            Assert.AreEqual(DayPhase.Malam, tod.CurrentPhase);
            tod.AdvanceTime(0.10f);
            Assert.AreEqual(DayPhase.Pagi, tod.CurrentPhase);
            Assert.AreEqual(0.05f, tod.NormalizedTime, 0.001f);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TimeOfDayController_Lock_BlocksNextPhaseAndContinuousAdvance()
    {
        var go = new GameObject("TODLockTest");
        var tod = go.AddComponent<TimeOfDayController>();
        try
        {
            tod.SetPhase(DayPhase.Senja);
            tod.ToggleLock();
            Assert.IsTrue(tod.IsLocked);

            tod.NextPhase();
            Assert.AreEqual(DayPhase.Senja, tod.CurrentPhase);
            tod.AdvanceTime(0.25f);
            Assert.AreEqual(0.50f, tod.NormalizedTime, 0.001f);

            tod.ToggleLock();
            Assert.IsFalse(tod.IsLocked);
            tod.NextPhase();
            Assert.AreEqual(DayPhase.Malam, tod.CurrentPhase);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TimeOfDayController_NightGlowFactor_ActiveAtSenjaMalamAndZeroAtSiang()
    {
        Assert.AreEqual(0f, TimeOfDayController.ComputeNightFactor(0.25f), 0.001f);
        Assert.Greater(TimeOfDayController.ComputeNightFactor(0.52f), 0.1f);
        Assert.AreEqual(1f, TimeOfDayController.ComputeNightFactor(0.75f), 0.001f);
    }

    [Test]
    public void SaveManager_SchemaV1Migration_AppliesSafeDefaultsAndPreservesBuildings()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_v1_test.json");
        try
        {
            string v1Json = @"{
  ""version"": 1,
  ""gridWidth"": 12,
  ""gridHeight"": 12,
  ""energy"": 85,
  ""reputation"": 92,
  ""milestone"": 2,
  ""served"": 7,
  ""marketLevel"": 2,
  ""marketXp"": 15,
  ""buildings"": [{ ""buildingId"": ""Stand Sesaji"", ""cellX"": 2, ""cellY"": 3, ""posX"": -2.0, ""posZ"": 1.0, ""hasWorldPos"": true, ""yaw"": 90.0, ""level"": 2 }]
}";
            System.IO.File.WriteAllText(tmp, v1Json);
            Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
            Assert.AreEqual(SaveManager.CurrentSchemaVersion, loaded.version);
            Assert.AreEqual(12, loaded.gridWidth);
            Assert.AreEqual(85, loaded.energy);
            Assert.AreEqual(1, loaded.buildings.Count);
            Assert.AreEqual("Stand Sesaji", loaded.buildings[0].buildingId);
            Assert.AreEqual(0.50f, loaded.timeOfDayNormalized, 0.001f);
            Assert.IsFalse(loaded.timeOfDayLocked);
            Assert.IsNotNull(loaded.storyState);
            Assert.IsNotNull(loaded.questState);
            Assert.IsNotNull(loaded.discoveredMemoryIds);
        }
        finally
        {
            if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
        }
    }

    [Test]
    public void SaveManager_SchemaV2RoundTrip_PreservesStoryQuestMemoriesAndTimeOfDay()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_v2_test.json");
        try
        {
            var save = new PasarSaveData
            {
                version = 2,
                energy = 120,
                marketLevel = 3,
                timeOfDayNormalized = 0.78f,
                timeOfDayLocked = true
            };
            save.storyState.currentChapterId = "ch_2";
            save.storyState.completedChapterIds.Add("ch_prologue");
            save.storyState.readChapterIds.Add("ch_prologue");
            save.questState.unlockedCatalogLabels.Add("Rumpun Bambu");
            save.discoveredMemoryIds.Add("mem_01_first_lantern");

            Assert.IsTrue(SaveManager.Save(save, tmp));
            Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
            Assert.AreEqual(2, loaded.version);
            Assert.AreEqual("ch_2", loaded.storyState.currentChapterId);
            Assert.IsTrue(loaded.storyState.completedChapterIds.Contains("ch_prologue"));
            Assert.IsTrue(loaded.questState.unlockedCatalogLabels.Contains("Rumpun Bambu"));
            Assert.IsTrue(loaded.discoveredMemoryIds.Contains("mem_01_first_lantern"));
            Assert.AreEqual(0.78f, loaded.timeOfDayNormalized, 0.001f);
            Assert.IsTrue(loaded.timeOfDayLocked);
        }
        finally
        {
            if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
        }
    }

    [Test]
    public void TweenJuice_EvaluatePopIn_StartsZeroAndSettlesAtOne()
    {
        Assert.AreEqual(0f, TweenJuice.EvaluatePopIn(0f), 0.001f);
        Assert.Greater(TweenJuice.EvaluatePopIn(0.7f), 1.0f);
        Assert.AreEqual(1f, TweenJuice.EvaluatePopIn(1f), 0.001f);
    }

    [Test]
    public void CurrencyManager_WoodStoneAndWarehouse_ClampsToCapacityAndScalesWithTierAndHut()
    {
        var gmGo = new GameObject("GM");
        var gm = gmGo.AddComponent<GridManager>();
        gm.InitForTest();
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.InitForTest();

        var hutGo = new GameObject("Hut");
        var hut = hutGo.AddComponent<Building>();
        hut.buildingId = "Hut";
        hut.placed = true;

        try
        {
            Assert.AreEqual(60, cm.WoodCapacity);
            cm.RecalculateWarehouseBonus();
            Assert.AreEqual(75, cm.WoodCapacity); // 60 + 15/Hut

            gm.Expand(2, silent: true); // tier 1 -> +20
            Assert.AreEqual(95, cm.WoodCapacity);
            cm.AddWood(500);
            Assert.AreEqual(95, cm.Wood);
        }
        finally
        {
            Object.DestroyImmediate(hutGo);
            Object.DestroyImmediate(cmGo);
            Object.DestroyImmediate(gmGo);
        }
    }

    [Test]
    public void CurrencyManager_ExpansionTiers_TotalCostsMatchDesignSpec()
    {
        int sumEnergy = 0, sumWood = 0, sumStone = 0;
        for (int i = 0; i < 5; i++)
        {
            var req = CurrencyManager.GetExpansionRequirementForTier(i);
            sumEnergy += req.energy;
            sumWood += req.wood;
            sumStone += req.stone;
        }
        Assert.AreEqual(675, sumEnergy);
        Assert.AreEqual(98, sumWood);
        Assert.AreEqual(88, sumStone);
    }

    [Test]
    public void Electricity_UpkeepScalesAndZeroIsImmediateLoss()
    {
        var go = new GameObject("Grid economy");
        var cm = go.AddComponent<CurrencyManager>();
        cm.InitForTest();
        try
        {
            for (int i = 0; i < 3; i++)
            {
                var stall = new GameObject("Stall");
                stall.transform.SetParent(go.transform);
                stall.AddComponent<ProductionBuilding>().placed = true;
            }
            cm.RestorePower(10, 0);
            Assert.AreEqual(6, cm.Demand);
            cm.TickPower(5);
            Assert.AreEqual(5, cm.Energy);
            var pond = new GameObject("Spring");
            pond.transform.SetParent(go.transform);
            var spring = pond.AddComponent<Building>();
            spring.buildingId = CurrencyManager.SpringId;
            spring.placed = true;
            cm.RefreshDemand();
            Assert.AreEqual(6, cm.Supply);
            Assert.AreEqual(0, cm.Generators);
            cm.TickPower(10);
            Assert.AreEqual(5, cm.Energy);
            Assert.IsTrue(cm.Spend(cm.Coins));
            Assert.IsFalse(cm.Lost);
            cm.RestorePower(5, 1);
            cm.TickPower(3);
            Assert.AreEqual(8, cm.Energy);
            spring.placed = false;
            cm.RefreshDemand();
            Assert.AreEqual(6, cm.Supply);
            cm.RestorePower(1, 0);
            cm.TickPower(1);
            Assert.IsTrue(cm.Lost);
            Assert.AreEqual(0, cm.Energy);
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void BuildingEffects_ProtectionAndCapacity_RespondToPlacedBuildings()
    {
        var sumurGo = new GameObject("Sumur");
        sumurGo.transform.position = Vector3.zero;
        var sumur = sumurGo.AddComponent<Building>();
        sumur.buildingId = "Sumur";
        sumur.placed = true;

        var menaraGo = new GameObject("Menara");
        menaraGo.transform.position = new Vector3(4f, 0f, 0f);
        var menara = menaraGo.AddComponent<Building>();
        menara.buildingId = "Menara Kentongan";
        menara.placed = true;

        var pendopoGo = new GameObject("Pendopo");
        var pendopo = pendopoGo.AddComponent<Building>();
        pendopo.buildingId = "Pendopo Agung";
        pendopo.placed = true;

        try
        {
            Assert.IsTrue(BuildingEffects.IsProtectedFromFire(new Vector3(3f, 0f, 0f)));
            Assert.IsFalse(BuildingEffects.IsProtectedFromFire(new Vector3(12f, 0f, 0f)));
            Assert.IsTrue(BuildingEffects.IsProtectedFromBandit(new Vector3(5f, 0f, 0f)));
            Assert.AreEqual(3, BuildingEffects.GetExtraVisitorCapacity()); // Pendopo Agung (+2) + Menara (+1)
        }
        finally
        {
            Object.DestroyImmediate(sumurGo);
            Object.DestroyImmediate(menaraGo);
            Object.DestroyImmediate(pendopoGo);
        }
    }

    [Test]
    public void VillageTradeUI_RequiresLevel4AndRespectsWarehouseCapacity()
    {
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.InitForTest();

        try
        {
            Assert.IsFalse(VillageTradeUI.TryBuyWood(10, 15)); // Lv 1 < 4
            cm.LoadState(50, 100, 1, 0, marketLevel: 4, marketXp: 0, wood: 20, stone: 15);
            Assert.IsTrue(VillageTradeUI.TryBuyWood(10, 15));
            Assert.AreEqual(40, cm.Coins);
            Assert.AreEqual(35, cm.Wood);
            Assert.IsTrue(VillageTradeUI.TrySellWood(20, 8));
            Assert.AreEqual(15, cm.Wood);
            Assert.AreEqual(48, cm.Coins);
        }
        finally
        {
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void TimeOfDayController_BuffsDisableWhenLocked()
    {
        var todGo = new GameObject("TOD");
        var tod = todGo.AddComponent<TimeOfDayController>();
        try
        {
            tod.SetPhase(DayPhase.Malam);
            tod.SetLocked(false);
            Assert.AreEqual(0.90f, tod.GetProductionModifier(), 0.01f);
            Assert.AreEqual(3, tod.GetVisitorFlowModifier());
            Assert.AreEqual(1.15f, tod.GetRewardModifier(), 0.01f);

            tod.SetLocked(true);
            Assert.AreEqual(1.00f, tod.GetProductionModifier(), 0.01f);
            Assert.AreEqual(0, tod.GetVisitorFlowModifier());
            Assert.AreEqual(1.00f, tod.GetRewardModifier(), 0.01f);
        }
        finally
        {
            Object.DestroyImmediate(todGo);
        }
    }

    [Test]
    public void MarketEventManager_CounterplayAndProgressiveDifficulty()
    {
        var cmGo = new GameObject("CM");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.InitForTest();

        var evGo = new GameObject("EVM");
        var ev = evGo.AddComponent<MarketEventManager>();

        var sumurGo = new GameObject("Sumur");
        sumurGo.transform.position = Vector3.zero;
        var sumur = sumurGo.AddComponent<Building>();
        sumur.buildingId = "Sumur";
        sumur.placed = true;

        try
        {
            Assert.Greater(MarketEventManager.GetEffectiveEventInterval(1), MarketEventManager.GetEffectiveEventInterval(6));
            Assert.Greater(MarketEventManager.GetProgressiveMaxConcurrentBonus(6), MarketEventManager.GetProgressiveMaxConcurrentBonus(1));

            ev.TriggerEvent(MarketEventType.KebakaranPasar);
            Assert.AreEqual(Building.MaxHp, sumur.hp); // protected by Sumur itself (dist=0 <= 6m)

            ev.TriggerEvent(MarketEventType.FestivalBulan);
            Assert.IsTrue(ev.IsFestivalActive);
        }
        finally
        {
            Object.DestroyImmediate(sumurGo);
            Object.DestroyImmediate(evGo);
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void SpiritSpeechBubbleUI_PoolCapsAt4AndPrioritizesHigherPriority()
    {
        var canvasGo = new GameObject("HUD Canvas");
        canvasGo.AddComponent<Canvas>();
        var bubbleGo = new GameObject("BubbleUI");
        var bubble = bubbleGo.AddComponent<SpiritSpeechBubbleUI>();
        var targets = new GameObject[5];
        for (int i = 0; i < 5; i++) targets[i] = new GameObject("NPC_" + i);

        try
        {
            for (int i = 0; i < 4; i++)
                Assert.IsTrue(bubble.Show(targets[i].transform, "Ambient " + i, 5f, BubblePriority.Ambient));
            Assert.AreEqual(4, bubble.ActiveBubbleCount);

            // Another Ambient should be evicted or allowed cleanly without exceeding 4
            Assert.IsTrue(bubble.Show(targets[4].transform, "Quest!", 5f, BubblePriority.QuestOrEvent));
            Assert.AreEqual(4, bubble.ActiveBubbleCount);

            // Lower priority Ambient when pool has QuestOrEvent should still never exceed 4
            Assert.IsTrue(bubble.ActiveBubbleCount <= SpiritSpeechBubbleUI.MaxPoolSize);
        }
        finally
        {
            for (int i = 0; i < 5; i++) Object.DestroyImmediate(targets[i]);
            Object.DestroyImmediate(bubbleGo);
            Object.DestroyImmediate(canvasGo);
        }
    }

    [Test]
    public void SaveManager_SchemaV2RoundTrip_PreservesWoodStoneAndBuildingHp()
    {
        string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pasar_v2_hp_test.json");
        try
        {
            var save = new PasarSaveData { version = 2, energy = 90, wood = 44, stone = 33 };
            save.buildings.Add(new SavedBuilding { buildingId = "Stand Sesaji", hp = 65 });
            save.buildings.Add(new SavedBuilding { buildingId = "Sumur", hp = 0 }); // simulates legacy v1 without hp

            Assert.IsTrue(SaveManager.Save(save, tmp));
            Assert.IsTrue(SaveManager.TryLoad(tmp, out var loaded));
            Assert.AreEqual(44, loaded.wood);
            Assert.AreEqual(33, loaded.stone);
            Assert.AreEqual(65, loaded.buildings[0].hp);
            Assert.AreEqual(100, loaded.buildings[1].hp); // migrated default
        }
        finally
        {
            if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp);
        }
    }

    [Test]
    public void BuildSettings_IncludesTutorialAtIndex2()
    {
        var scenes = EditorBuildSettings.scenes;
        Assert.GreaterOrEqual(scenes.Length, 3, "Build Settings must include MainMenu (0), GameplayDemo (1), and Tutorial (2).");
        Assert.IsTrue(scenes[2].enabled, "Scene 2 (Tutorial) must be enabled.");
        Assert.AreEqual("Assets/Scenes/Tutorial.unity", scenes[2].path);
    }

    [Test]
    public void TutorialOverrideProfile_ResetAll_RestoresCampaignDefaults()
    {
        var go = new GameObject("TutorialOverrideTest");
        var profile = go.AddComponent<TutorialOverrideProfile>();
        typeof(TutorialOverrideProfile).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(profile, null);
        profile.EnableSandbox(allowTradePreview: true, disableRandomEvents: true);
        profile.SetAllowedBuildings("Stand Sesaji");
        profile.SetPathGuard(true, 1);

        Assert.IsTrue(profile.IsTutorialScene);
        Assert.IsTrue(profile.AllowTradePreview);
        Assert.IsTrue(profile.DisableRandomEvents);
        Assert.IsFalse(profile.IsBuildingAllowed("Warung Dupa"));

        Object.DestroyImmediate(go);
        Assert.IsTrue(TutorialOverrideProfile.Active == null);
    }

    [Test]
    public void TutorialScene_HasIsolatedStartStockPropsAndSellableExtra()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Tutorial.unity", OpenSceneMode.Single);
        Assert.IsTrue(scene.IsValid());

        var cm = Object.FindFirstObjectByType<CurrencyManager>();
        Assert.IsNotNull(cm);
        Assert.AreEqual(40, cm.startEnergy);
        Assert.AreEqual(0, cm.startWood);
        Assert.AreEqual(0, cm.startStone);

        var gm = Object.FindFirstObjectByType<GridManager>();
        Assert.IsNotNull(gm);
        Assert.AreEqual(10, gm.gridWidth);
        Assert.AreEqual(10, gm.gridHeight);

        var props = Object.FindObjectsByType<TerrainProp>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(3, props.Length, "Tutorial must start with exactly 3 props (1 Pine, 1 Rock, 1 Bush).");

        var extraCart = GameObject.Find("TutorialExtra_Cart");
        Assert.IsNotNull(extraCart, "TutorialExtra_Cart must exist for Step 3 right-click sell practice.");
        Assert.IsTrue(extraCart.GetComponent<Building>().placed);

        var tod = Object.FindFirstObjectByType<TimeOfDayController>();
        Assert.IsNotNull(tod);
        Assert.AreEqual(DayPhase.Senja, tod.CurrentPhase);

        var probes = Object.FindObjectsByType<DiagProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(0, probes.Length);
    }

    [Test]
    public void TutorialDialoguePool_JsonIsValidAndMatchesSchema()
    {
        var ta = Resources.Load<TextAsset>("Data/tutorial_dialogue_pool");
        Assert.IsNotNull(ta, "Assets/Resources/Data/tutorial_dialogue_pool.json must exist.");
        StringAssert.Contains("\"schemaVersion\": \"1.0.0\"", ta.text);
        StringAssert.Contains("\"npc_to_npc\"", ta.text);
        StringAssert.Contains("\"kitsune\"", ta.text);
        StringAssert.Contains("\"roh_leluhur\"", ta.text);
        StringAssert.Contains("\"proximity_encounter\"", ta.text);
    }

    [Test]
    public void TutorialController_AdvancesStep1ToStep4_OnMatchingEvents()
    {
        var go = new GameObject("TutCtrlTest");
        var profile = go.AddComponent<TutorialOverrideProfile>();
        var ctrl = go.AddComponent<TutorialController>();

        try
        {
            ctrl.EnterStep(TutorialStep.Step1_Camera);
            ctrl.HandleCameraInput(1.6f, true);
            Assert.AreEqual(TutorialStep.Step2_Clear, ctrl.CurrentStep);

            ctrl.OnResourcesChanged(30, 3, 3);
            Assert.AreEqual(TutorialStep.Step3_BuildAndSell, ctrl.CurrentStep);

            ctrl.OnBuildingPlaced("Stand Sesaji", "Essential", true, "Sesaji Bunga");
            ctrl.OnExtraPropSold();
            Assert.AreEqual(TutorialStep.Step4_Npc, ctrl.CurrentStep);

            ctrl.OnSpiritInteracted("Roh Leluhur");
            ctrl.OnVisitorServed("Sesaji Bunga", ItemType.Sesaji, 5, 1);
            Assert.AreEqual(TutorialStep.Step5_PathNight, ctrl.CurrentStep);
        }
        finally
        {
            profile.ResetAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TutorialStep3_SellExtraProp_Refunds40PercentAndBlocksSellingFirstStall()
    {
        var cmGo = new GameObject("CMTutSell");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.startEnergy = 20; cm.startWood = 0; cm.startStone = 0;
        typeof(CurrencyManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(cm, null);

        var placerGo = new GameObject("PlacerTutSell");
        var placer = placerGo.AddComponent<BuildingPlacer>();

        var profileGo = new GameObject("TutProfileSell");
        var profile = profileGo.AddComponent<TutorialOverrideProfile>();

        var standGo = new GameObject("StandSesaji");
        var stand = standGo.AddComponent<Building>();
        stand.buildingId = "Stand Sesaji"; stand.cost = 15; stand.placed = true;

        var cartGo = new GameObject("TutorialExtra_Cart");
        var cart = cartGo.AddComponent<Building>();
        cart.buildingId = "Cart"; cart.cost = 10; cart.woodCost = 3; cart.placed = true;

        try
        {
            profile.EnableSandbox(false, true);
            profile.SetSellProtection(stand, cart);

            Assert.IsFalse(profile.CanSellBuilding(stand), "Stand Sesaji must be protected during Step 3.");
            Assert.IsTrue(profile.CanSellBuilding(cart), "TutorialExtra_Cart must be sellable during Step 3.");

            int energyBefore = cm.Coins;
            int woodBefore = cm.Wood;
            placer.TrySellBuilding(stand);
            Assert.AreEqual(energyBefore, cm.Coins, "Selling protected Stand Sesaji must not grant refund.");

            placer.TrySellBuilding(cart);
            Assert.AreEqual(energyBefore + 4, cm.Coins, "40% of 10 Energy = +4 Energy.");
            Assert.AreEqual(woodBefore + 1, cm.Wood, "floor(40% of 3 Wood) = +1 Wood.");
        }
        finally
        {
            if (standGo != null) Object.DestroyImmediate(standGo);
            if (cartGo != null) Object.DestroyImmediate(cartGo);
            profile.ResetAll();
            Object.DestroyImmediate(profileGo);
            Object.DestroyImmediate(placerGo);
            Object.DestroyImmediate(cmGo);
        }
    }

    [Test]
    public void TutorialStep5_PathGuard_PreventsSpendingReservedLampuMaterials()
    {
        var go = new GameObject("TutStep5Test");
        var profile = go.AddComponent<TutorialOverrideProfile>();
        var ctrl = go.AddComponent<TutorialController>();

        try
        {
            ctrl.EnterStep(TutorialStep.Step5_PathNight);
            Assert.IsTrue(profile.RestrictPathDragToSingleTile);
            Assert.AreEqual(1, profile.MaxTutorialPathsAllowed);
            Assert.IsTrue(profile.IsBuildingAllowed("Path Batu"));
            Assert.IsTrue(profile.IsBuildingAllowed("Lampu Jalan"));
            Assert.IsFalse(profile.IsBuildingAllowed("Warung Dupa"));
        }
        finally
        {
            profile.ResetAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void TutorialStep6_TradePreviewUnlocksRealExpand_WithoutMovingExistingBuildings()
    {
        var gmGo = new GameObject("GMTutStep6");
        var gm = gmGo.AddComponent<GridManager>();
        gm.gridWidth = 10; gm.gridHeight = 10; gm.maxWidth = 20; gm.maxHeight = 20;
        typeof(GridManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(gm, null);

        var cmGo = new GameObject("CMTutStep6");
        var cm = cmGo.AddComponent<CurrencyManager>();
        cm.startEnergy = 30; cm.startWood = 0; cm.startStone = 0;
        typeof(CurrencyManager).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(cm, null);

        var fogGo = new GameObject("FogTutStep6");
        var fog = fogGo.AddComponent<LockedAreaFog>();
        fog.RefreshFog();
        float northBefore = fog.GetCurtain(0).position.z;

        var standGo = new GameObject("StandTut6");
        var stand = standGo.AddComponent<Building>();
        Vector3 standWorldBefore = gm.GridToWorld(2, 2);
        standGo.transform.position = standWorldBefore;
        gm.PlaceBuilding(stand, 2, 2);

        var tutGo = new GameObject("TutStep6");
        var profile = tutGo.AddComponent<TutorialOverrideProfile>();
        typeof(TutorialOverrideProfile).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(profile, null);
        var ctrl = tutGo.AddComponent<TutorialController>();

        try
        {
            ctrl.EnterStep(TutorialStep.Step6_TradeFog);
            Assert.IsFalse(profile.AllowTradePreview);
            ctrl.AdvanceStep6ATo6B();
            Assert.IsTrue(profile.AllowTradePreview);

            // Lv 1 trade succeeds under AllowTradePreview
            Assert.IsTrue(VillageTradeUI.TryBuyWood(10, 15));
            Assert.IsTrue(VillageTradeUI.TryBuyStone(10, 12));
            ctrl.OnVillageTraded("Desa Alasjati", "Kayu", 15, -10);
            Assert.AreEqual(2, ctrl.Step6SubPhase);

            // Real 1x expansion 10x10 -> 12x12
            Assert.IsTrue(gm.Expand(2));
            fog.RefreshFog();
            ctrl.OnAreaExpanded(gm.gridWidth, gm.gridHeight);

            Assert.AreEqual(12, gm.gridWidth);
            Assert.Greater(fog.GetCurtain(0).position.z, northBefore, "LockedAreaFog must recede +2m.");
            Assert.AreEqual(standWorldBefore, standGo.transform.position, "Existing building must not move.");
            Assert.AreEqual(TutorialStep.Step7_Complete, ctrl.CurrentStep);
        }
        finally
        {
            Object.DestroyImmediate(tutGo);
            Assert.IsTrue(TutorialOverrideProfile.Active == null, "OnDestroy must clean up TutorialOverrideProfile.");
            Object.DestroyImmediate(standGo);
            Object.DestroyImmediate(fogGo);
            Object.DestroyImmediate(cmGo);
            Object.DestroyImmediate(gmGo);
        }
    }

    [Test]
    public void TutorialSkip_MidStep_ResetsTimeScaleAndOverridesCleanly()
    {
        Time.timeScale = 2f;
        var go = new GameObject("TutSkipTest");
        var profile = go.AddComponent<TutorialOverrideProfile>();
        var ctrl = go.AddComponent<TutorialController>();

        try
        {
            ctrl.EnterStep(TutorialStep.Step6_TradeFog);
            ctrl.AdvanceStep6ATo6B();
            ctrl.SkipTutorial();

            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.IsFalse(SaveManager.PendingLoad);
            Assert.IsFalse(profile.AllowTradePreview);
            Assert.AreEqual(1, PlayerPrefs.GetInt(TutorialController.TutorialCompletedKey, 0));
        }
        finally
        {
            PlayerPrefs.DeleteKey(TutorialController.TutorialCompletedKey);
            profile.ResetAll();
            Object.DestroyImmediate(go);
        }
    }

    [Test]
    public void MainMenuUI_StartRouting_RoutesToTutorialWhenUncompletedAndCampaignWhenCompleted()
    {
        int prev = PlayerPrefs.GetInt(TutorialController.TutorialCompletedKey, -1);
        try
        {
            PlayerPrefs.SetInt(TutorialController.TutorialCompletedKey, 0);
            Assert.AreEqual(GameFlow.TutorialScene, MainMenuUI.ResolveStartTargetScene());

            PlayerPrefs.SetInt(TutorialController.TutorialCompletedKey, 1);
            Assert.AreEqual(GameFlow.GameScene, MainMenuUI.ResolveStartTargetScene());
        }
        finally
        {
            if (prev < 0) PlayerPrefs.DeleteKey(TutorialController.TutorialCompletedKey);
            else PlayerPrefs.SetInt(TutorialController.TutorialCompletedKey, prev);
        }
    }

    [Test]
    public void TutorialStep5_PathPlacerLimit_BlocksSecondPathTile()
    {
        var placerGo = new GameObject("PlacerPathLimit");
        var placer = placerGo.AddComponent<BuildingPlacer>();
        var profileGo = new GameObject("ProfilePathLimit");
        var profile = profileGo.AddComponent<TutorialOverrideProfile>();
        var pathGo = new GameObject("PlacedPath1");
        var pathB = pathGo.AddComponent<Building>();
        pathB.buildingId = "Path Batu";
        pathB.isWalkablePath = true;
        pathB.placed = true;

        try
        {
            profile.EnableSandbox(false, true);
            profile.SetPathGuard(true, 1);
            Assert.IsFalse(placer.CanPlaceTutorialPath("Path Batu"), "Second Path Batu must be blocked when MaxTutorialPathsAllowed == 1.");
            Assert.IsTrue(placer.CanPlaceTutorialPath("Lampu Jalan"), "Lampu Jalan must remain allowed.");
        }
        finally
        {
            profile.ResetAll();
            Object.DestroyImmediate(pathGo);
            Object.DestroyImmediate(profileGo);
            Object.DestroyImmediate(placerGo);
        }
    }

    [Test]
    public void SpiritSpeechBubbleUI_ComputeZoomScale_ScalesInverselyWithCameraDistance()
    {
        float nearScale = SpiritSpeechBubbleUI.ComputeZoomScale(14f);
        float midScale = SpiritSpeechBubbleUI.ComputeZoomScale(34f);
        float farScale = SpiritSpeechBubbleUI.ComputeZoomScale(56f);

        Assert.AreEqual(1.0f, midScale, 0.01f);
        Assert.Greater(nearScale, midScale, "Zooming closer must enlarge dialogue bubble.");
        Assert.Less(farScale, midScale, "Zooming away must shrink dialogue bubble.");
    }

    [Test]
    public void SaveManager_MultiSlot_SavesAndLoadsIndependently()
    {
        string oldDirectory = SaveManager.TestDirectory;
        SaveManager.TestDirectory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString());
        string p2 = SaveManager.GetSlotPath(2);
        string p3 = SaveManager.GetSlotPath(3);
        int prevSlot = SaveManager.ActiveSlot;
        try
        {
            var d2 = new PasarSaveData { energy = 123, marketLevel = 2, savedAt = "2026-12-17 16:30" };
            var d3 = new PasarSaveData { energy = 456, marketLevel = 5, savedAt = "2026-12-17 16:35" };

            Assert.IsTrue(SaveManager.SaveToSlot(d2, 2));
            Assert.IsTrue(SaveManager.SaveToSlot(d3, 3));
            Assert.IsTrue(SaveManager.HasValidSave(2));
            Assert.IsTrue(SaveManager.HasValidSave(3));
            Assert.IsTrue(SaveManager.HasAnyValidSave());

            Assert.IsTrue(SaveManager.TryLoadSlot(2, out var loaded2));
            Assert.IsTrue(SaveManager.TryLoadSlot(3, out var loaded3));
            Assert.AreEqual(123, loaded2.energy);
            Assert.AreEqual(456, loaded3.energy);
            d3.energyTarget = 620;
            d3.buildings.Add(new SavedBuilding { buildingId = "Stand Sesaji", stock = 2, productionTimer = 1.5f });
            Assert.IsTrue(SaveManager.SaveToSlot(d3, 3));
            Assert.IsTrue(SaveManager.TryLoadSlot(3, out var updated));
            Assert.AreEqual(620, updated.energyTarget);
            Assert.AreEqual(2, updated.buildings[0].stock);
            Assert.AreEqual(1.5f, updated.buildings[0].productionTimer);
            Assert.IsFalse(SaveManager.SaveToSlot(d3, 0));
            StringAssert.Contains("Slot 2", SaveManager.FormatSlotSummary(2));
            StringAssert.Contains("123 Koin", SaveManager.FormatSlotSummary(2));
        }
        finally
        {
            SaveManager.TestDirectory = oldDirectory;
            SaveManager.ActiveSlot = prevSlot;
            if (System.IO.File.Exists(p2)) System.IO.File.Delete(p2);
            if (System.IO.File.Exists(p3)) System.IO.File.Delete(p3);
            var dir = System.IO.Path.GetDirectoryName(p2);
            if (System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir);
        }
    }
}
