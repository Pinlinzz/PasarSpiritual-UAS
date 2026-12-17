using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameFlow
{
    public const string MenuScene = "MainMenu";
    public const string GameScene = "GameplayDemo";
    public const string TutorialScene = "Tutorial";

    public static void Play() { Time.timeScale = 1f; SceneManager.LoadScene(GameScene); }
    public static void PlayTutorial() { Time.timeScale = 1f; SceneManager.LoadScene(TutorialScene); }
    public static void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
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
