using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsMenu : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    private bool loading;

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Back()
    {
        if (loading) return;
        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogError($"Add the scene '{mainMenuSceneName}' to the Build Profiles scene list.", this);
            return;
        }
        loading = true;
        SceneManager.LoadSceneAsync(mainMenuSceneName);
    }
}
