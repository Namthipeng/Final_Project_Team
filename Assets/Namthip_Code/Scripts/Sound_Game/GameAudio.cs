using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public static GameAudio I { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip levelMusic;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.35f;

    [Header("Player")]
    public AudioClip playerShoot;
    public AudioClip playerReload;
    public AudioClip playerHurt;
    public AudioClip playerDie;

    [Header("Enemy")]
    public AudioClip enemyShoot;
    public AudioClip enemyDie;

    [Header("Level")]
    public AudioClip winSound;

    [Range(0f, 1f)][SerializeField] private float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        I = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = levelMusic;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;
        musicSource.ignoreListenerPause = true;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        if (levelMusic != null) musicSource.Play();
    }

    private void OnDestroy()
    {
        if (I == this) I = null;
    }

    // เสียง 2D (ไม่ขึ้นกับตำแหน่ง) เช่น เสียงของผู้เล่น
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (I == null || clip == null) return;
        I.sfxSource.PlayOneShot(clip, volume * I.sfxVolume);
    }

    // เสียง 3D ที่ตำแหน่งในโลก เช่น ศัตรูยิง (ไกลก็เบา)
    public static void PlayAt(AudioClip clip, Vector3 pos, float volume = 1f)
    {
        if (I == null || clip == null) return;
        AudioSource.PlayClipAtPoint(clip, pos, volume * I.sfxVolume);
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }
}