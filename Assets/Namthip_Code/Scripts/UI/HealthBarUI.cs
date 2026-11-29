using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text label;        // ไม่ใส่ก็ได้
    [SerializeField] private float smooth = 8f;     // ความนุ่มของแถบ

    private float targetValue = 1f;

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateBar;

        // กรณี Player ส่งค่าก่อน UI เปิด ให้ดึงค่าล่าสุดมาแสดงทันที
        if (GameEvents.LastMaxHealth > 0)
        {
            UpdateBar(GameEvents.LastHealth, GameEvents.LastMaxHealth);
            slider.value = targetValue;
        }
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateBar;
    }

    private void Update()
    {
        slider.value = Mathf.Lerp(slider.value, targetValue, smooth * Time.deltaTime);
    }

    private void UpdateBar(int current, int max)
    {
        targetValue = max > 0 ? (float)current / max : 0f;
        if (label != null) label.text = $"{current} / {max}";
    }
}