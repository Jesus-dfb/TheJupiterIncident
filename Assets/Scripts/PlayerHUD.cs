using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private Text healthText;
    [SerializeField] private Text ammoText;
    [SerializeField] private PlayerShield playerShield;
    [SerializeField] private Image shieldFill;
    [SerializeField] private Text shieldText;

    private void OnEnable()
    {
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerShooting == null)
            playerShooting = FindAnyObjectByType<PlayerShooting>();
        if (playerShield == null)
            playerShield = FindAnyObjectByType<PlayerShield>();

        if (playerHealth != null)
            playerHealth.HealthChanged += UpdateHealth;
        if (playerShooting != null)
            playerShooting.AmmoChanged += UpdateAmmo;
        if (playerShield != null)
            playerShield.ShieldChanged += UpdateShield;
        Refresh();
    }

    private void Start()
    {
        // All player components have initialized their resources by Start.
        Refresh();
    }

    private void Refresh()
    {
        if (playerHealth != null)
            UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        if (playerShooting != null)
            UpdateAmmo(playerShooting.CurrentAmmo, playerShooting.MaxAmmo);
        if (playerShield != null)
            UpdateShield(playerShield.CurrentCharge, playerShield.MaxCharge, playerShield.IsActive);
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHealth;
        if (playerShooting != null)
            playerShooting.AmmoChanged -= UpdateAmmo;
        if (playerShield != null)
            playerShield.ShieldChanged -= UpdateShield;
    }

    private void UpdateHealth(int current, int maximum)
    {
        SetText(healthText, $"HEALTH  {current} / {maximum}");
    }

    private void UpdateAmmo(int current, int maximum)
    {
        SetText(ammoText, playerShooting.InfiniteAmmo ? "AMMO  ∞" : $"AMMO  {current} / {maximum}");
    }

    private void UpdateShield(float current, float maximum, bool active)
    {
        if (shieldFill != null)
        {
            float fraction = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
            // This solid-color Image has no sprite: scale its width from its left pivot.
            shieldFill.rectTransform.localScale = new Vector3(fraction, 1f, 1f);
            shieldFill.color = current <= 0f ? new Color(1f, 0.45f, 0.15f) :
                active ? new Color(0.3f, 1f, 1f) : new Color(0.12f, 0.65f, 0.85f);
        }
        SetText(shieldText, $"SHIELD {current:0.0} s");
    }

    private static void SetText(Text target, string value)
    {
        if (target == null) return;
        if (target.font == null)
            target.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        target.text = value;
    }
}
