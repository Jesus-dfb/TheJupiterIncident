using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1000)]
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource pauseMusicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip inGameMusic;
    [SerializeField] private AudioClip pauseMenuMusic;
    [SerializeField] private string[] menuScenes = { "MainMenu", "LevelSelector", "Credits" };

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }
    public AudioMixerGroup SfxGroup => sfxGroup;
    private bool paused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("Audio.MasterVolume", 1f));
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("Audio.MusicVolume", 0.5f));
        SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("Audio.SfxVolume", 1f));
        // Music is paused explicitly so the separate pause track can still play.
        musicSource.ignoreListenerPause = true;
        pauseMusicSource.ignoreListenerPause = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this) return;
        // AudioMixer parameters must be applied after Awake/OnEnable.
        ApplyVolumes();
        // Also support entering Play directly into a scene already open in the editor.
        if (musicSource.clip == null)
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        paused = false;
        pauseMusicSource.Stop();
        AudioListener.pause = false;
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (source != musicSource && source != pauseMusicSource && source.gameObject.scene == scene)
                source.outputAudioMixerGroup = sfxGroup;
        }

        bool isMenu = System.Array.IndexOf(menuScenes, scene.name) >= 0;
        AudioClip clip = isMenu ? menuMusic : inGameMusic;
        if (isMenu && musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.Stop();
        musicSource.clip = clip;
        if (clip != null) musicSource.Play();
    }

    public void SetPaused(bool value)
    {
        if (paused == value) return;
        paused = value;
        if (value)
        {
            musicSource.Pause();
            pauseMusicSource.clip = pauseMenuMusic;
            if (pauseMenuMusic != null) pauseMusicSource.Play();
        }
        else
        {
            pauseMusicSource.Stop();
            musicSource.UnPause();
        }
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        SetVolume("MasterVolume", "Audio.MasterVolume", MasterVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        SetVolume("MusicVolume", "Audio.MusicVolume", MusicVolume);
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        SetVolume("SfxVolume", "Audio.SfxVolume", SfxVolume);
    }

    private void SetVolume(string parameter, string key, float value)
    {
        mixer.SetFloat(parameter, ToDecibels(value));
        PlayerPrefs.SetFloat(key, value);
    }

    private static float ToDecibels(float value) => value <= 0f ? -80f : Mathf.Log10(value) * 20f;

    private void ApplyVolumes()
    {
        mixer.SetFloat("MasterVolume", ToDecibels(MasterVolume));
        mixer.SetFloat("MusicVolume", ToDecibels(MusicVolume));
        mixer.SetFloat("SfxVolume", ToDecibels(SfxVolume));
    }

    private void OnApplicationPause(bool value)
    {
        if (value && Instance == this) PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        if (Instance == this) PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }
}
