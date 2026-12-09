using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float _raydistance;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Looting _lootingScript;
    [SerializeField] private VictoryManager _victoryManager;

    private CarController lastCarController = null;

    public void OnInteract(InputAction.CallbackContext context)
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);

        if (lastCarController != null)
        {
            if (!lastCarController.IsInCar || lastCarController.IsInTransition) return;
            lastCarController.ExitCar();
            lastCarController = null;
        }
        else if (Physics.Raycast(ray, out RaycastHit hit, _raydistance))
        {
            lastCarController = hit.collider.gameObject.GetComponentsInParent<CarController>().FirstOrDefault();
            lastCarController?.EnterCar(); // Enter car if script found otherwise do nothing

            // Check if the hit object has the "Loot" tag and call the LootingItem method
            if (hit.collider.CompareTag("Loot"))
            {
                _lootingScript.LootingItem(hit.collider.gameObject);
            }
            else if (hit.collider.CompareTag("Fuel"))
            {
                _victoryManager.PickUpFuel(hit.collider.gameObject);
                Debug.Log("Picked up a fuel");
            }
            else if (hit.collider.CompareTag("EscapePlane"))
            {
                _victoryManager.TryToEscape();
            }
        }
    }
}
