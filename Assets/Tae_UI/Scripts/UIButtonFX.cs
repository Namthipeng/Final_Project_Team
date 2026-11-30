using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[AddComponentMenu("Cyber UI/UI Button FX")]
[RequireComponent(typeof(RectTransform))]
public class UIButtonFX : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler, ISubmitHandler
{
    [Header("Motion")]
    [Tooltip("Scale multiplier while hovered.")]
    [SerializeField] private float hoverScale = 1.06f;
    [Tooltip("Pixels the element slides while hovered (+ = right).")]
    [SerializeField] private float hoverSlideX = 14f;
    [Tooltip("Scale multiplier while held down.")]
    [SerializeField] private float pressScale = 0.96f;
    [Tooltip("Higher = snappier.")]
    [SerializeField] private float speed = 14f;

    [Header("Glow outline")]
    [SerializeField] private bool useGlow = true;
    [SerializeField] private Color glowColor = new Color(1f, 0.09f, 0.49f, 0.9f);
    [SerializeField] private Vector2 glowDistance = new Vector2(5f, -5f);

    [Header("Sound (empty = use the shared clips from UISoundSetup)")]
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;
    [Range(0f, 1f)][SerializeField] private float hoverVolume = 0.55f;
    [Range(0f, 1f)][SerializeField] private float clickVolume = 1f;

    private RectTransform rt;
    private Selectable selectable;
    private Outline glow;
    private Vector3 baseScale;
    private Vector2 basePos;
    private bool hovered, pressed;

    public static UIButtonFX Apply(Selectable target)
    {
        if (target == null) return null;
        var fx = target.GetComponent<UIButtonFX>();
        return fx != null ? fx : target.gameObject.AddComponent<UIButtonFX>();
    }

    private void Awake()
    {
        rt = (RectTransform)transform;
        selectable = GetComponent<Selectable>();
        baseScale = rt.localScale;
        basePos = rt.anchoredPosition;

        if (transform.parent != null &&
            transform.parent.GetComponent<LayoutGroup>() != null) hoverSlideX = 0f;

        if (!useGlow) return;
        if (GetComponent<Graphic>() == null) return;
        glow = GetComponent<Outline>();
        if (glow == null) glow = gameObject.AddComponent<Outline>();
        glow.effectDistance = glowDistance;
        glow.useGraphicAlpha = false;
        glow.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
    }

    private void OnDisable()
    {
        hovered = pressed = false;
        if (rt != null) { rt.localScale = baseScale; rt.anchoredPosition = basePos; }
        if (glow != null) glow.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
    }

    private bool Usable
    {
        get { return selectable == null || selectable.IsInteractable(); }
    }

    private void Update()
    {
        bool on = hovered && Usable;
        float t = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);

        float s = on ? (pressed ? pressScale : hoverScale) : 1f;
        rt.localScale = Vector3.Lerp(rt.localScale, baseScale * s, t);

        Vector2 target = on ? basePos + new Vector2(hoverSlideX, 0f) : basePos;
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, target, t);

        if (glow != null)
        {
            float a = Mathf.Lerp(glow.effectColor.a, on ? glowColor.a : 0f, t);
            glow.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, a);
        }
    }

    private void Enter()
    {
        if (hovered || !Usable) return;
        hovered = true;
        UISound.Play(hoverClip != null ? hoverClip : UISound.DefaultHover, hoverVolume);
    }

    private void Exit()
    {
        hovered = false;
        pressed = false;
    }

    private void Click()
    {
        if (!Usable) return;
        UISound.Play(clickClip != null ? clickClip : UISound.DefaultClick, clickVolume);
    }

    public void OnPointerEnter(PointerEventData e) { Enter(); }
    public void OnPointerExit(PointerEventData e) { Exit(); }
    public void OnSelect(BaseEventData e) { Enter(); }
    public void OnDeselect(BaseEventData e) { Exit(); }
    public void OnPointerUp(PointerEventData e) { pressed = false; }
    public void OnSubmit(BaseEventData e) { Click(); }

    public void OnPointerDown(PointerEventData e)
    {
        if (!Usable) return;
        pressed = true;
        Click();
    }
}
