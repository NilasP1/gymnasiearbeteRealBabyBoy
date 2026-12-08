using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryManager : MonoBehaviour
{
    public int FuelAmount = 0;
    public TextMeshProUGUI InventoryFuelDisplay;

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

    // Update is called once per frame
    void Update()
    {
        
    }
}
