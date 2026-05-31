using Mirror;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnHealthChanged))]
    public int health = 3;

    public Slider healthSlider;
    public TMP_Text healthText;

    void Start()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = 3;
            healthSlider.value = health;
        }
        UpdateHealthUI();
    }

    public void TakeDamage(int amount)
    {
        if (!isServer) return;
        health -= amount;
        if (health <= 0)
        {
            // Удаляем игрока с сервера
            NetworkServer.Destroy(gameObject);
        }
    }

    void OnHealthChanged(int oldHealth, int newHealth)
    {
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = health;
        if (healthText != null)
            healthText.text = $"HP: {health}";
    }
}