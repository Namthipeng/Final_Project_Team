using UnityEngine;

[AddComponentMenu("Audio/Music Cue")]
public class MusicCue : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] private bool loop = true;

    private void Start()
    {
        if (AudioManager.I == null)
        {
            Debug.LogWarning("[MusicCue] ไม่เจอ AudioManager ในซีนนี้ และไม่มีตัวที่ค้างมาจากซีนก่อน เพลงจะไม่เล่น", this);
            return;
        }
        AudioManager.I.PlayMusic(music, loop);
    }
}
