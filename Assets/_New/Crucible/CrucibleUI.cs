using UnityEngine;
using UnityEngine.UI;

public class CrucibleUI : MonoBehaviour
{
    [SerializeField] private Crucible crucible;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Text healthText;

    void OnEnable()
    {
        Crucible.HealthChanged += UpdateHealthUI;
        UpdateHealthUI(crucible.Health);
    }

    void OnDisable()
    {
        Crucible.HealthChanged -= UpdateHealthUI;
    }

    private void UpdateHealthUI(int health)
    {
        healthFillImage.fillAmount = (float)health / crucible.MaxHealth;
        healthText.text = health.ToString() + " / " + crucible.MaxHealth.ToString();
    }

}
