using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    [SerializeField] private string level1SceneName = "Level1";
    [SerializeField] private string level2SceneName = "Level 2";
    [SerializeField] private string level3SceneName = "Level3";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private Button[] buttons;
    private bool loading;

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void PlayLevel1() => LoadScene(level1SceneName);
    public void PlayLevel2() => LoadScene(level2SceneName);
    public void PlayLevel3() => LoadScene(level3SceneName);
    public void Back() => LoadScene(mainMenuSceneName);

    private void LoadScene(string sceneName)
    {
        if (loading) return;
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Add the scene '{sceneName}' to the Build Profiles scene list.", this);
            return;
        }

        loading = true;
        foreach (Button button in buttons)
            if (button != null) button.interactable = false;
        SceneManager.LoadSceneAsync(sceneName);
    }
}
