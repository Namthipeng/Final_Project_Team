using UnityEngine;

[CreateAssetMenu(fileName = "SfxLibrary", menuName = "Audio/SFX Library")]
public class SfxLibrary : ScriptableObject
{
    [Header("ผู้เล่น")]
    public AudioClip playerShoot;
    public AudioClip playerReload;
    public AudioClip playerHurt;
    public AudioClip playerDie;
    [Tooltip("กดยิงตอนกระสุนหมดเกลี้ยง")]
    public AudioClip outOfAmmo;

    [Header("ศัตรู")]
    public AudioClip enemyShoot;
    public AudioClip enemyHit;
    public AudioClip enemyDie;

    [Header("ด่าน")]
    public AudioClip heal;
    public AudioClip win;

    [Header("ความดังตามกลุ่ม")]
    [Range(0f, 1f)] public float weaponVolume = 0.65f;
    [Range(0f, 1f)] public float impactVolume = 0.9f;
    [Range(0f, 1f)] public float pickupVolume = 1f;

    private static SfxLibrary cached;
    public static SfxLibrary Lib
    {
        get
        {
            if (cached == null) cached = Resources.Load<SfxLibrary>("SfxLibrary");
            return cached;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache() { cached = null; }

    public static void PlayerShoot() { Play2D(Lib != null ? Lib.playerShoot : null, Vol(l => l.weaponVolume)); }
    public static void PlayerReload() { Play2D(Lib != null ? Lib.playerReload : null, Vol(l => l.weaponVolume)); }
    public static void PlayerHurt() { Play2D(Lib != null ? Lib.playerHurt : null, Vol(l => l.impactVolume)); }
    public static void PlayerDie() { Play2D(Lib != null ? Lib.playerDie : null, Vol(l => l.impactVolume)); }
    public static void OutOfAmmo() { Play2D(Lib != null ? Lib.outOfAmmo : null, Vol(l => l.weaponVolume)); }
    public static void Heal() { Play2D(Lib != null ? Lib.heal : null, Vol(l => l.pickupVolume)); }
    public static void Win() { Play2D(Lib != null ? Lib.win : null, Vol(l => l.pickupVolume)); }

    public static void EnemyShoot(Vector3 at) { Play3D(Lib != null ? Lib.enemyShoot : null, at, Vol(l => l.weaponVolume)); }
    public static void EnemyHit(Vector3 at) { Play3D(Lib != null ? Lib.enemyHit : null, at, Vol(l => l.impactVolume)); }
    public static void EnemyDie(Vector3 at) { Play3D(Lib != null ? Lib.enemyDie : null, at, Vol(l => l.impactVolume)); }

    private static float Vol(System.Func<SfxLibrary, float> pick)
    {
        return Lib != null ? pick(Lib) : 1f;
    }

    private static void Play2D(AudioClip clip, float volume)
    {
        if (clip == null) return;
        AudioManager.SFX(clip, volume);
    }

    private static void Play3D(AudioClip clip, Vector3 at, float volume)
    {
        if (clip == null) return;
        AudioManager.SFXAt(clip, at, volume);
    }
}
