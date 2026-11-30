using UnityEngine;

public interface IUISoundPlayer
{
    void PlayUISound(AudioClip clip, float volume);
}

public static class UISound
{
    public static IUISoundPlayer Player;

    public static float Volume = 1f;

    public static bool Muted;

    public static AudioClip DefaultHover;
    public static AudioClip DefaultClick;

    private static AudioSource fallback;

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null || Muted) return;
        float v = Mathf.Clamp01(volume) * Mathf.Clamp01(Volume);
        if (v <= 0.001f) return;

        if (Player != null) { Player.PlayUISound(clip, v); return; }
        Fallback().PlayOneShot(clip, v);
    }

    public static void PlayHover(float volume = 0.6f) { Play(DefaultHover, volume); }
    public static void PlayClick(float volume = 1f) { Play(DefaultClick, volume); }

    private static AudioSource Fallback()
    {
        if (fallback != null) return fallback;
        var go = new GameObject("~UISound (fallback)");
        go.hideFlags = HideFlags.HideAndDontSave;
        Object.DontDestroyOnLoad(go);
        fallback = go.AddComponent<AudioSource>();
        fallback.playOnAwake = false;
        fallback.spatialBlend = 0f;
        return fallback;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Player = null;
        fallback = null;
        DefaultHover = null;
        DefaultClick = null;
        Volume = 1f;
        Muted = false;
    }
}
