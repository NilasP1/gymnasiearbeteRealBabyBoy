using UnityEngine;

public class CarHealth : MonoBehaviour
{
    public float CurrentCarHealth;
    public float MaxCarHealth = 5000f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentCarHealth = MaxCarHealth;
    }

    public void CarTakeDamage(float amount)
    {
        CurrentCarHealth -= amount;
    }
}
