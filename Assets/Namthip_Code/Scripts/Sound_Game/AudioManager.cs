using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public enum AudioType
{
    Music,
    Effect
}

[DefaultExecutionOrder(-150)]
public class AudioManager : MonoBehaviour, IUISoundPlayer
{
    public static AudioManager I { get; private set; }

    [Header("Mixer")]
    private AudioMixerGroup musicGroup;
    private AudioMixerGroup effectGroup;

    [Header("เพลง")]
    [SerializeField] private float musicFadeSeconds = 0.6f;

    private AudioSource musicAudioSource;
    private AudioSource effectAudioSource;
    private Coroutine fadeRoutine;

    public AudioClip CurrentMusic
    {
        get { return musicAudioSource != null ? musicAudioSource.clip : null; }
    }

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        musicAudioSource = gameObject.AddComponent<AudioSource>();
        musicAudioSource.loop = true;
        musicAudioSource.playOnAwake = false;
        musicAudioSource.spatialBlend = 0f;
        musicAudioSource.ignoreListenerPause = true;
        musicAudioSource.outputAudioMixerGroup = musicGroup;

        effectAudioSource = gameObject.AddComponent<AudioSource>();
        effectAudioSource.playOnAwake = false;
        effectAudioSource.spatialBlend = 0f;
        effectAudioSource.volume = 1f;
        effectAudioSource.outputAudioMixerGroup = effectGroup;

        UISound.Player = this;

        ApplyMusicVolume(SettingsPanel.MusicVolume);
        SettingsPanel.MusicVolumeChanged += ApplyMusicVolume;
    }

    private void OnDestroy()
    {
        if (I != this) return;
        SettingsPanel.MusicVolumeChanged -= ApplyMusicVolume;
        if (ReferenceEquals(UISound.Player, this)) UISound.Player = null;
        I = null;
    }

    private void ApplyMusicVolume(float v)
    {
        if (musicAudioSource != null && fadeRoutine == null) musicAudioSource.volume = v;
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null) { StopMusic(); return; }
        if (musicAudioSource.clip == clip && musicAudioSource.isPlaying) return;

        musicAudioSource.loop = loop;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(SwapMusic(clip));
    }

    public void StopMusic()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = null;
        if (musicAudioSource != null) musicAudioSource.Stop();
    }

    private IEnumerator SwapMusic(AudioClip clip)
    {
        float target = SettingsPanel.MusicVolume;
        float fade = Mathf.Max(musicFadeSeconds, 0.01f);

        if (musicAudioSource.isPlaying)
        {
            float from = musicAudioSource.volume;
            for (float t = 0f; t < fade; t += Time.unscaledDeltaTime)
            {
                musicAudioSource.volume = Mathf.Lerp(from, 0f, t / fade);
                yield return null;
            }
        }

        musicAudioSource.clip = clip;
        musicAudioSource.volume = 0f;
        musicAudioSource.Play();

        for (float t = 0f; t < fade; t += Time.unscaledDeltaTime)
        {
            musicAudioSource.volume = Mathf.Lerp(0f, SettingsPanel.MusicVolume, t / fade);
            yield return null;
        }
        musicAudioSource.volume = SettingsPanel.MusicVolume;
        fadeRoutine = null;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        effectAudioSource.PlayOneShot(clip, Mathf.Clamp01(volume) * SettingsPanel.SfxVolume);
    }

    public void PlaySFX(AudioClip clip, AudioType audioType)
    {
        if (clip == null) return;
        switch (audioType)
        {
            case AudioType.Music:
                musicAudioSource.PlayOneShot(clip, SettingsPanel.MusicVolume);
                break;
            case AudioType.Effect:
                PlaySFX(clip, 1f);
                break;
        }
    }

    public void PlaySFXAt(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, Mathf.Clamp01(volume) * SettingsPanel.SfxVolume);
    }

    public void PlayUISound(AudioClip clip, float volume)
    {
        if (clip == null) return;
        effectAudioSource.PlayOneShot(clip, volume);
    }

    public static void Music(AudioClip clip, bool loop = true)
    {
        if (I != null) I.PlayMusic(clip, loop);
    }

    public static void SFX(AudioClip clip, float volume = 1f)
    {
        if (I != null) I.PlaySFX(clip, volume);
    }

    public static void SFXAt(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (I != null) I.PlaySFXAt(clip, position, volume);
    }
}
