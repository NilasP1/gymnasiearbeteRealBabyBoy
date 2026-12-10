using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class VictoryManager : MonoBehaviour
{
    public int FuelAmount = 0;
    public TextMeshProUGUI InventoryFuelDisplay;
    public Image GameOverFadeOut;
    public bool IsGameOver = false;

    public void PickUpFuel(GameObject PickedUpObject)
    {
        FuelAmount++;
        InventoryFuelDisplay.text = $"Current Fuel Amount:" + FuelAmount.ToString() + "\nFuel Needed For Plane: 5";
        Destroy(PickedUpObject);
    }

    public void TryToEscape()
    {
        if (FuelAmount >= 5)
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            return;
        }
    }

    public void GameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    public IEnumerator GameOverSequence()
    {
        IsGameOver = true;
        GameOverFadeOut.gameObject.SetActive(true);
        float duration = 2f; // Duration of the fade
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Debug.Log("Fading out..." + elapsed);
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            GameOverFadeOut.color = new Color(GameOverFadeOut.color.r, GameOverFadeOut.color.g, GameOverFadeOut.color.b, alpha);
            yield return null;
        }

        SceneManager.LoadScene("MainMenu");
    }
}               