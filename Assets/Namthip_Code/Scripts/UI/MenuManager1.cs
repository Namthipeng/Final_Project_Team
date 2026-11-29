using UnityEngine;

public class MenuAudio : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip clickSound;

    [Header("Volume")]
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.5f;
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    private void Start()
    {
        if (music != null) musicSource.Play();
    }

    // ผูกกับ OnClick ของทุกปุ่ม
    public void PlayClick()
    {
        if (clickSound != null) sfxSource.PlayOneShot(clickSound, sfxVolume);
    }
}