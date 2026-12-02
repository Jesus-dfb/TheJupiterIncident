using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LandingRestart : MonoBehaviour
{
    [Min(0f)] public float delay = 2.5f;
    [Header("Level Progression")]
    [SerializeField] private string[] levelScenes = { "Level1", "Level 2", "Level3" };
    [SerializeField] private string finalScene = "LevelSelector";

    private bool landed;
    private void OnCollisionEnter(Collision collision)
    {
        PlayerHealth player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (landed || player == null || player.IsDead) return;

        string destination = GetNextScene(SceneManager.GetActiveScene().name);
        if (string.IsNullOrEmpty(destination)) return;
        if (!Application.CanStreamedLevelBeLoaded(destination))
        {
            Debug.LogError($"Add the scene '{destination}' to the Build Profiles scene list.", this);
            return;
        }

        landed = true;
        StartCoroutine(AdvanceLevel(destination));
    }

    private string GetNextScene(string currentScene)
    {
        // Menus may sit between gameplay scenes in Build Settings.
        for (int i = 0; i < levelScenes.Length; i++)
            if (levelScenes[i] == currentScene)
                return i + 1 < levelScenes.Length ? levelScenes[i + 1] : finalScene;
        return null;
    }

    private IEnumerator AdvanceLevel(string destination)
    {
        yield return new WaitForSeconds(delay);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(destination);
    }
}
