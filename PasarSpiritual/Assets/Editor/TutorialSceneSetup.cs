using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TutorialSceneSetup
{
    [MenuItem("PasarSpiritual/Setup Tutorial Scene (Opsi B)")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Tutorial.unity", OpenSceneMode.Single);
        if (!scene.IsValid()) { Debug.LogError("Cannot open Assets/Scenes/Tutorial.unity"); return; }

        // 1. CurrencyManager: 40 E, 0 Kayu, 0 Batu
        var cm = Object.FindFirstObjectByType<CurrencyManager>();
        if (cm != null)
        {
            cm.startEnergy = 40;
            cm.startWood = 0;
            cm.startStone = 0;
            EditorUtility.SetDirty(cm);
        }

        // 2. GridManager: 10x10 isolated grid
        var gm = Object.FindFirstObjectByType<GridManager>();
        if (gm != null)
        {
            gm.gridWidth = 10;
            gm.gridHeight = 10;
            gm.maxWidth = 20;
            gm.maxHeight = 20;
            EditorUtility.SetDirty(gm);
        }

        // 3. Remove legacy TutorialManager & DiagProbe if present
        foreach (var oldTm in Object.FindObjectsByType<TutorialManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(oldTm.gameObject);
        foreach (var dp in Object.FindObjectsByType<DiagProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(dp);

        // 4. Ensure TimeOfDayController (Senja)
        var tod = Object.FindFirstObjectByType<TimeOfDayController>();
        if (tod == null)
            tod = new GameObject("TimeOfDayController").AddComponent<TimeOfDayController>();
        tod.SetPhase(DayPhase.Senja);

        // 5. Ensure TutorialOverrideProfile, TutorialController, TutorialBannerUI
        var ctrlGo = GameObject.Find("TutorialController");
        if (ctrlGo == null) ctrlGo = new GameObject("TutorialController");
        if (ctrlGo.GetComponent<TutorialOverrideProfile>() == null) ctrlGo.AddComponent<TutorialOverrideProfile>();
        if (ctrlGo.GetComponent<TutorialBannerUI>() == null) ctrlGo.AddComponent<TutorialBannerUI>();
        var ctrl = ctrlGo.GetComponent<TutorialController>() ?? ctrlGo.AddComponent<TutorialController>();
        ctrl.rohLeluhurPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/NPC_Roh_Leluhur.prefab");
        EditorUtility.SetDirty(ctrl);

        // 6. Ensure exactly 3 starter TerrainProps (1 Pine, 1 Rock, 1 Bush) near center
        foreach (var p in Object.FindObjectsByType<TerrainProp>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(p.gameObject);

        CreateStarterProp("TutorialProp_Pine", TerrainProp.Kind.Pine, "Assets/Environment/SacredValley/Prefabs/Tree_ValleyCanopy_01.prefab", new Vector3(-3f, 0f, 2f));
        CreateStarterProp("TutorialProp_Rock", TerrainProp.Kind.Rock, "Assets/Environment/SacredValley/Prefabs/Prop_RockCluster.prefab", new Vector3(3f, 0f, 2f));
        CreateStarterProp("TutorialProp_Bush", TerrainProp.Kind.Bush, "Assets/Environment/SacredValley/Prefabs/Prop_FlowerBush.prefab", new Vector3(0f, 0f, 4f));

        // 7. Ensure 1 pre-placed extra sellable prop (Buildable_Cart) outside Stand Sesaji target zone
        var oldCart = GameObject.Find("TutorialExtra_Cart");
        if (oldCart != null) Object.DestroyImmediate(oldCart);
        var cartPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Buildable_Cart.prefab");
        if (cartPrefab != null)
        {
            var cart = (GameObject)PrefabUtility.InstantiatePrefab(cartPrefab);
            cart.name = "TutorialExtra_Cart";
            cart.transform.position = new Vector3(4f, 0f, -4f);
            var b = cart.GetComponent<Building>() ?? cart.AddComponent<Building>();
            b.buildingId = "Cart";
            b.cost = 10;
            b.woodCost = 3;
            b.stoneCost = 0;
            b.placed = true;
            if (cart.GetComponentInChildren<Collider>() == null) cart.AddComponent<BoxCollider>();
        }

        // 8. Ensure Kitsune mentor NPC marker exists (recreate from LivingWorld prefab)
        var oldKitsune = GameObject.Find("NPC_Kitsune");
        if (oldKitsune != null) Object.DestroyImmediate(oldKitsune);
        var kitsunePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LivingWorld/Prefabs/NPC_Kitsune.prefab");
        GameObject kitsune = kitsunePrefab != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(kitsunePrefab)
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        kitsune.name = "NPC_Kitsune";
        kitsune.transform.position = new Vector3(-2f, 0f, -5f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[TutorialSceneSetup] Tutorial.unity configured for Opsi B (10x10, 40E/0K/0B, 3 props, TutorialExtra_Cart, Senja).");
    }

    static void CreateStarterProp(string name, TerrainProp.Kind kind, string fallbackModelPath, Vector3 pos)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(fallbackModelPath);
        GameObject go = model != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(model)
            : GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        var prop = go.GetComponent<TerrainProp>() ?? go.AddComponent<TerrainProp>();
        prop.kind = kind;
        if (go.GetComponentInChildren<Collider>() == null) go.AddComponent<BoxCollider>();
    }
}
