using UnityEngine;

public class PlayerDifficultyZones : MonoBehaviour
{
    public DifficultyControler difficultyControler;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player entered a difficulty zone: " + other.tag);

        switch (other.tag)
        {
            case "EasyZone":
                Debug.Log("Entered Easy Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.Easy);
                break;
            case "NormalZone":
                Debug.Log("Entered Normal Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.Normal);
                break;
            case "HardZone":
                Debug.Log("Entered Hard Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.Hard);
                break;
            case "UltraZone":
                Debug.Log("Entered Ultra Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.Ultra);
                break;
            case "ExpertZone":
                Debug.Log("Entered Expert Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.Expert);
                break;
            case "HyperMegaUltraDeluxeMaxExtremeEliteDifficultZone":
                Debug.Log("Entered HyperMegaUltraDeluxeMaxExtremeEliteDifficult Zone");
                difficultyControler.SetDifficulty(DifficultyControler.Difficulty.HyperMegaUltraDeluxeMaxExtremeEliteDifficult);
                break;
        }
    }
}
