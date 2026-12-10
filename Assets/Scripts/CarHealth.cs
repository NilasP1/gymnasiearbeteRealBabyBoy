using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class CarHealth : MonoBehaviour
{
    public float CurrentCarHealth;
    public float MaxCarHealth = 5000f;
    public ParticleSystem CarExplosion;
    public VictoryManager victoryManager; // Reference to the VictoryManager script

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentCarHealth = MaxCarHealth;
    }

    public void CarTakeDamage(float amount)
    {
        CurrentCarHealth -= amount;

        if (CurrentCarHealth <= 0)
        {
            CurrentCarHealth = 0;
            // Handle car destruction or game over logic here
            StartCoroutine(CarDestructionAndEndGame());
            Debug.Log("Car destroyed!");
        }
    }

    public IEnumerator CarDestructionAndEndGame()
    {
        if (CarExplosion != null)
        {
            CarExplosion.gameObject.SetActive(true);
            CarExplosion.Play();
            yield return new WaitForSeconds(CarExplosion.main.duration);

            // After the explosion effect game over
            victoryManager.GameOver();
        }
    }
}
