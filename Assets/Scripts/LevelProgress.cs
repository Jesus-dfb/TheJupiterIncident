using UnityEngine;
using UnityEngine.SceneManagement;

// Scene loading is the single save point, regardless of how the level was opened.
public static class LevelProgress
{
    private const string LastLevelKey = "Progress.LastPlayedLevel";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        // Avoid duplicate listeners when Enter Play Mode has domain reload disabled.
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void SaveInitialLevel()
    {
        SaveLevel(SceneManager.GetActiveScene().name);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) SaveLevel(scene.name);
    }

    private static bool IsGameplayLevel(string sceneName)
    {
        return sceneName == "Level1" || sceneName == "Level 2" || sceneName == "Level3";
    }

    private static void SaveLevel(string sceneName)
    {
        if (!IsGameplayLevel(sceneName)) return;
        PlayerPrefs.SetString(LastLevelKey, sceneName);
        PlayerPrefs.Save();
    }

    public static string GetContinueScene(string firstLevel)
    {
        string savedLevel = PlayerPrefs.GetString(LastLevelKey, firstLevel);
        return IsGameplayLevel(savedLevel) && Application.CanStreamedLevelBeLoaded(savedLevel)
            ? savedLevel : firstLevel;
    }
}
