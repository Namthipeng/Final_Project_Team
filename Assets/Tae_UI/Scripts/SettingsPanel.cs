using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("Cyber UI/Settings Panel")]
public class SettingsPanel : MonoBehaviour
{
    public const string KeyMusic = "opt_music_volume";
    public const string KeySfx = "opt_sfx_volume";
    public const string KeyFullscreen = "opt_fullscreen";

    [Header("Widgets")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Value labels (optional)")]
    [SerializeField] private TMPro.TextMeshProUGUI musicValueLabel;
    [SerializeField] private TMPro.TextMeshProUGUI sfxValueLabel;

    public static float MusicVolume { get; private set; }
    public static float SfxVolume { get; private set; }
    public static bool Fullscreen { get; private set; }

    public static event System.Action<float> MusicVolumeChanged;
    public static event System.Action<float> SfxVolumeChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Load()
    {
        MusicVolume = PlayerPrefs.GetFloat(KeyMusic, 0.8f);
        SfxVolume = PlayerPrefs.GetFloat(KeySfx, 1f);
        Fullscreen = PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;

        UISound.Volume = SfxVolume;
        if (MusicVolumeChanged != null) MusicVolumeChanged(MusicVolume);
        if (SfxVolumeChanged != null) SfxVolumeChanged(SfxVolume);
    }

    private void OnEnable()
    {
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f; musicSlider.maxValue = 1f;
            musicSlider.SetValueWithoutNotify(MusicVolume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f; sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(SfxVolume);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }
        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(Fullscreen);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }
        RefreshLabels();
    }

    private void OnDisable()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
        if (MusicVolumeChanged != null) MusicVolumeChanged(MusicVolume);
        RefreshLabels();
    }

    public void SetSfxVolume(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(KeySfx, SfxVolume);
        UISound.Volume = SfxVolume;
        if (SfxVolumeChanged != null) SfxVolumeChanged(SfxVolume);
        RefreshLabels();
    }

    public void SetFullscreen(bool on)
    {
        Fullscreen = on;
        PlayerPrefs.SetInt(KeyFullscreen, on ? 1 : 0);
        Screen.fullScreen = on;
    }

    public void ResetToDefaults()
    {
        SetMusicVolume(0.8f);
        SetSfxVolume(1f);
        SetFullscreen(true);
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(MusicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(SfxVolume);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(Fullscreen);
        RefreshLabels();
    }

    private void RefreshLabels()
    {
        if (musicValueLabel != null) musicValueLabel.text = Mathf.RoundToInt(MusicVolume * 100f) + "%";
        if (sfxValueLabel != null) sfxValueLabel.text = Mathf.RoundToInt(SfxVolume * 100f) + "%";
    }
}
