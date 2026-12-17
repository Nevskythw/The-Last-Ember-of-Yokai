using UnityEngine;
using UnityEngine.UI;

public class AkariHealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariHealth playerHealth;
    [SerializeField] private Image fillImage;

    private void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogError("AkariHealthBarUI: Player Health is not assigned.");
            return;
        }

        if (fillImage == null)
        {
            Debug.LogError("AkariHealthBarUI: Fill Image is not assigned.");
            return;
        }

        playerHealth.HealthChanged += UpdateHealthBar;

        UpdateHealthBar(
            playerHealth.CurrentHealth,
            playerHealth.MaxHealth
        );
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        fillImage.fillAmount = maxHealth > 0
            ? (float)currentHealth / maxHealth
            : 0f;
    }
}
