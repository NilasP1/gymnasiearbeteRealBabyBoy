using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float CurrentPlayerHealth;
    public float MaxPlayerHealth = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentPlayerHealth = MaxPlayerHealth;
    }

    public void PlayerTakeDamage(float amount)
    {
        CurrentPlayerHealth -= amount;
    }
}
