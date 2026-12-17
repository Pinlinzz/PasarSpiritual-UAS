using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Temporary review scene builder for Sacred Valley Phase 1 Starter Kit.
// Does NOT modify MainMenu.unity, GameplayDemo.unity, or EditorBuildSettings.
public static class SacredValleyPreviewSceneBuilder
{
    const string BasePath = "Assets/Models/Phase1_Blockout/";
    const string PreviewScenePath = "Assets/Scenes/_Preview_SacredValley_Review.unity";

    [MenuItem("PasarSpiritual/Create Sacred Valley Review Scene")]
    public static void BuildPreviewScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        SpawnModel("Terrain_SacredValley_Blockout_120m.obj", Vector3.zero, addMeshCollider: true);
        SpawnModel("Water_SacredRiver_and_Pond.obj", Vector3.zero, false);
        SpawnModel("Path_Stone_Valley_MainRoutes.obj", new Vector3(0f, 0.03f, 0f), false);

        // Place zone landmarks & sample supporting props at GDD anchor coordinates
        SpawnModel("Landmark_SacredEntrance_Gate_v2.obj", new Vector3(0f, 0.5f, -52f), false);
        SpawnModel("Landmark_AncestorPavilion_v2.obj", new Vector3(38f, 3.2f, 34f), false);
        SpawnModel("Bridge_Modular_Wood_6m.obj", new Vector3(24f, 0.3f, -7f), false);
        SpawnModel("Bench_Rest_Spirit.obj", new Vector3(6f, 0.05f, 4f), false);
        SpawnModel("Signpost_SacredValley.obj", new Vector3(2f, 0.05f, -8f), false);
        SpawnModel("Tree_ValleyCanopy_01.obj", new Vector3(-16f, 0.4f, 12f), false);
        SpawnModel("Prop_BambooCluster.obj", new Vector3(-36f, 2.0f, 29f), false);
        SpawnModel("Prop_FlowerBush.obj", new Vector3(-6f, 0.05f, 8f), false);
        SpawnModel("Prop_RockCluster.obj", new Vector3(14f, 0.2f, -14f), false);
        SpawnModel("Prop_TallGrass_Clump.obj", new Vector3(-10f, 0.1f, -12f), false);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 48f, -72f);
            cam.transform.LookAt(new Vector3(0f, 1f, 0f));
        }

        EditorSceneManager.SaveScene(scene, PreviewScenePath);
        Debug.Log("[SacredValleyPreview] Created temporary review scene at " + PreviewScenePath);
    }

    static GameObject SpawnModel(string fileName, Vector3 pos, bool addMeshCollider)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BasePath + fileName);
        if (prefab == null)
        {
            Debug.LogWarning("[SacredValleyPreview] Missing model: " + BasePath + fileName);
            return null;
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one;
        if (addMeshCollider)
        {
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
                if (mf.gameObject.GetComponent<MeshCollider>() == null)
                    mf.gameObject.AddComponent<MeshCollider>();
        }
        return go;
    }
}
