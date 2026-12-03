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
}
