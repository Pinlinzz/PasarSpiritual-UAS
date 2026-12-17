using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameFlow
{
    public const string MenuScene = "MainMenu";
    public const string GameScene = "GameplayDemo";
    public const string TutorialScene = "Tutorial";

    public static void Play() => LeafCurtain.LoadMarket();
    public static void PlayTutorial() { Time.timeScale = 1f; SceneManager.LoadScene(TutorialScene); }
    public static void Restart()
    {
        var scene = SceneManager.GetActiveScene().name;
        if (scene == GameScene) Play();
        else { Time.timeScale = 1f; SceneManager.LoadScene(scene); }
    }
    public static void ToMenu() { Time.timeScale = 1f; SceneManager.LoadScene(MenuScene); }

    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
