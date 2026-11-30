using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private TMP_Text current;
    [SerializeField] private TMP_Text reserve;
    [SerializeField] private Image reloadFill;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color emptyColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color reloadColor = new Color(1f, 0.75f, 0.1f, 1f);

    private PlayerController player;
    private bool reloading;

    private void OnEnable()
    {
        GameEvents.OnPlayerAmmoChanged += Refresh;
        Refresh(GameEvents.LastAmmo, GameEvents.LastReserve, GameEvents.LastReloading);
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerAmmoChanged -= Refresh;
    }

    private void Update()
    {
        if (reloadFill == null) return;

        if (!reloading)
        {
            if (reloadFill.gameObject.activeSelf) reloadFill.gameObject.SetActive(false);
            return;
        }

        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (player == null) return;

        if (!reloadFill.gameObject.activeSelf) reloadFill.gameObject.SetActive(true);
        reloadFill.fillAmount = Mathf.Clamp01(reloadFill.fillAmount + Time.deltaTime / Mathf.Max(player.reloadTime, 0.01f));
    }

    private void Refresh(int ammo, int reserveAmmo, bool isReloading)
    {
        reloading = isReloading;

        if (current != null)
        {
            current.text = isReloading ? "--" : ammo.ToString();
            current.color = isReloading ? reloadColor : (ammo <= 0 ? emptyColor : normalColor);
        }
        if (reserve != null) reserve.text = "/ " + reserveAmmo;

        if (reloadFill == null) return;
        if (isReloading) reloadFill.fillAmount = 0f;
        reloadFill.gameObject.SetActive(isReloading);
    }
}
