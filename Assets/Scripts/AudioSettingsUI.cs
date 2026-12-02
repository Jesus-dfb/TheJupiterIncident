using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Text masterValue;
    [SerializeField] private Text musicValue;
    [SerializeField] private Text sfxValue;

    private void OnEnable()
    {
        GameAudio audio = GameAudio.Instance;
        if (audio == null) return;
        masterSlider.SetValueWithoutNotify(audio.MasterVolume);
        musicSlider.SetValueWithoutNotify(audio.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
        UpdateLabels();
    }

    public void SetMasterVolume(float value)
    {
        GameAudio.Instance?.SetMasterVolume(value);
        UpdateLabels();
    }

    public void SetMusicVolume(float value)
    {
        GameAudio.Instance?.SetMusicVolume(value);
        UpdateLabels();
    }

    public void SetSfxVolume(float value)
    {
        GameAudio.Instance?.SetSfxVolume(value);
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        masterValue.text = Mathf.RoundToInt(masterSlider.value * 100f) + "%";
        musicValue.text = Mathf.RoundToInt(musicSlider.value * 100f) + "%";
        sfxValue.text = Mathf.RoundToInt(sfxSlider.value * 100f) + "%";
    }

    public void Close() => gameObject.SetActive(false);

    private void OnDisable() => PlayerPrefs.Save();
}
