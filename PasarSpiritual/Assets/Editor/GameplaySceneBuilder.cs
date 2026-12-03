using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class GameplaySceneBuilder
{
    [MenuItem("Tools/Pasar Spiritual/Build GameplayDemo")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // lighting: sunset directional + ambient
        RenderSettings.ambientLight = new Color(0.35f, 0.32f, 0.38f);
        var sun = new GameObject("Sunset_Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.55f, 0.25f);
        sun.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        // camera isometric
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(22, 16, -22);
        cam.transform.rotation = Quaternion.Euler(55, -45, 0);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.10f, 0.12f, 0.20f);

        // managers
        new GameObject("CurrencyManager").AddComponent<CurrencyManager>();
        var grid = new GameObject("GridManager").AddComponent<GridManager>();
        grid.gridWidth = 10; grid.gridHeight = 10; grid.tileSize = 2f;

        // spawner
        var spawner = new GameObject("VisitorSpawner").AddComponent<VisitorSpawner>();

        // terrain
        Place("Assets/Models/Terrain_Custom.fbx", Vector3.zero, Quaternion.identity);

        // production building: Warung Kerajinan (item Kain Batik)
        var warung = Place("Assets/Models/Warung_Kerajinan.fbx", new Vector3(0, 0, 0), Quaternion.identity);
        var prod = warung.AddComponent<ProductionBuilding>();
        prod.itemName = "Kain Batik";
        prod.productionTime = 8f;
        prod.maxStack = 3;
        prod.cost = 10;

        // decorative/buildable buildings
        Place("Assets/Models/Candi_Bentar.fbx", new Vector3(0, 0, 6), Quaternion.identity);
        Place("Assets/Models/Gazebo.fbx", new Vector3(5, 0, 4), Quaternion.identity);
        Place("Assets/Models/Hut.fbx", new Vector3(-6, 0, 3), Quaternion.identity);
        Place("Assets/Models/Market_Stand.fbx", new Vector3(6, 0, -2), Quaternion.identity);
        Place("Assets/Models/Cart.fbx", new Vector3(-4, 0, -3), Quaternion.identity);
        Place("Assets/Models/Sumur.fbx", new Vector3(-7, 0, 1), Quaternion.identity);
        Place("Assets/Models/StreetLamps.fbx", new Vector3(0, 0, -5), Quaternion.identity);
        Place("Assets/Models/Pendopo_Kecil.fbx", new Vector3(0, 0, -2), Quaternion.identity);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameplayDemo.unity");
        Debug.Log("GameplayDemo scene built: terrain + 8 buildings + managers + spawner");
    }

    static GameObject Place(string path, Vector3 pos, Quaternion rot)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Missing: " + path); return new GameObject(path); }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.position = pos;
        go.transform.rotation = rot;
        return go;
    }
}
