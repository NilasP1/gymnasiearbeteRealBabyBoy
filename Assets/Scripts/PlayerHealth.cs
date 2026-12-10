using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float CurrentPlayerHealth;
    public float MaxPlayerHealth = 100f;
    public VictoryManager victoryManager; // Reference to the VictoryManager script
    public Slider healthSlider; // Reference to the UI Slider for health

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentPlayerHealth = MaxPlayerHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = MaxPlayerHealth;
            healthSlider.value = CurrentPlayerHealth;
        }
    }

    public void PlayerTakeDamage(float amount)
    {
        CurrentPlayerHealth -= amount;

        if (healthSlider != null)
        {
            healthSlider.value = CurrentPlayerHealth;
        }

        if (CurrentPlayerHealth <= 0)
        {
            CurrentPlayerHealth = 0;
            // Handle player death or game over logic here
            Debug.Log("Player is dead!");
            victoryManager.GameOver();
        }
    }
}
