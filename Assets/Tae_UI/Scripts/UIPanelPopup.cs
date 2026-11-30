using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
[AddComponentMenu("Cyber UI/UI Panel Popup")]
public class UIPanelPopup : MonoBehaviour
{
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float fromScale = 0.75f;
    [SerializeField] private float overshoot = 1.06f;
    [SerializeField] private AudioClip openClip;
    [Range(0f, 1f)][SerializeField] private float openVolume = 1f;

    private CanvasGroup group;
    private RectTransform rt;
    private float timer;
    private bool playing;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rt = (RectTransform)transform;
    }

    private void OnEnable()
    {
        timer = 0f;
        playing = true;
        group.alpha = 0f;
        rt.localScale = Vector3.one * fromScale;

        if (openClip != null) UISound.Play(openClip, openVolume);
    }

    private void OnDisable()
    {
        playing = false;
        if (group != null) group.alpha = 1f;
        if (rt != null) rt.localScale = Vector3.one;
    }

    private void Update()
    {
        if (!playing) return;

        timer += Time.unscaledDeltaTime;
        float t = duration > 0f ? Mathf.Clamp01(timer / duration) : 1f;

        group.alpha = t;

        float eased = 1f - Mathf.Pow(1f - t, 3f);
        float s = t < 0.7f
            ? Mathf.Lerp(fromScale, overshoot, eased / 0.7f)
            : Mathf.Lerp(overshoot, 1f, (t - 0.7f) / 0.3f);
        rt.localScale = Vector3.one * s;

        if (t < 1f) return;

        rt.localScale = Vector3.one;
        group.alpha = 1f;
        playing = false;
    }
}
