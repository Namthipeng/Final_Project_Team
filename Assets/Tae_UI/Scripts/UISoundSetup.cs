using UnityEngine;

[AddComponentMenu("Cyber UI/UI Sound Setup")]
[DefaultExecutionOrder(-200)]
public class UISoundSetup : MonoBehaviour
{
    [Header("Shared clips")]
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;

    [Header("Master UI sfx volume")]
    [Range(0f, 1f)]
    [SerializeField] private float uiVolume = 1f;

    private void Awake()
    {
        UISound.DefaultHover = hoverClip;
        UISound.DefaultClick = clickClip;
        UISound.Volume = uiVolume;
    }
}
