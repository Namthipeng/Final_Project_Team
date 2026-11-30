using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private Image ghost;
    [SerializeField] private TMP_Text label;

    [SerializeField] private float fillSpeed = 14f;
    [SerializeField] private float ghostDelay = 0.45f;
    [SerializeField] private float ghostSpeed = 1.6f;

    [SerializeField] private Color healthyColor = new Color(1f, 0.09f, 0.49f, 1f);
    [SerializeField] private Color lowColor = new Color(1f, 0.75f, 0.1f, 1f);
    [Range(0f, 1f)][SerializeField] private float lowThreshold = 0.3f;

    private float target = 1f;
    private float ghostHold;

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateBar;

        if (GameEvents.LastMaxHealth > 0)
        {
            UpdateBar(GameEvents.LastHealth, GameEvents.LastMaxHealth);
            if (fill != null) fill.fillAmount = target;
            if (ghost != null) ghost.fillAmount = target;
        }
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateBar;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (fill != null)
        {
            fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, target, fillSpeed * dt * Mathf.Max(Mathf.Abs(fill.fillAmount - target), 0.05f));
            fill.color = Color.Lerp(lowColor, healthyColor, Mathf.InverseLerp(0f, lowThreshold, target));
        }

        if (ghost == null) return;

        if (ghostHold > 0f) { ghostHold -= dt; return; }
        ghost.fillAmount = Mathf.MoveTowards(ghost.fillAmount, target, ghostSpeed * dt);
    }

    private void UpdateBar(int current, int max)
    {
        float next = max > 0 ? (float)current / max : 0f;

        if (ghost != null && next < target) ghostHold = ghostDelay;
        if (ghost != null && next > target) ghost.fillAmount = next;

        target = next;
        if (label != null) label.text = current + " / " + max;
    }
}
