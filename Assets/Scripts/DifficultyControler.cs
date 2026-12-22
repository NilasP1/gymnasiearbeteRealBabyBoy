using System.Collections;
using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class DifficultyControler : MonoBehaviour
{
    [SerializeField] private ZombieManager zombieManager;
    public Difficulty currentDifficulty;

    [SerializeField] private int EasyZombieCount = 5;
    [SerializeField] private int NormalZombieCount = 10;
    [SerializeField] private int HardZombieCount = 20;
    [SerializeField] private int UltraZombieCount = 30;
    [SerializeField] private int expertZombieCount = 50;
    [SerializeField] private int HyperMegaUltraDeluxeMaxExtremeEliteDifficultZombieCount = 100;

    public bool CurrentlyHoardEventActive = false;

    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;

        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                ChangeDifficulty(EasyZombieCount);
                break;
            case Difficulty.Normal:
                ChangeDifficulty(NormalZombieCount);
                break;
            case Difficulty.Hard:
                ChangeDifficulty(HardZombieCount);
                break;
            case Difficulty.Ultra:
                ChangeDifficulty(UltraZombieCount);
                break;
            case Difficulty.Expert:
                ChangeDifficulty(expertZombieCount);
                break;
            case Difficulty.HyperMegaUltraDeluxeMaxExtremeEliteDifficult:
                ChangeDifficulty(HyperMegaUltraDeluxeMaxExtremeEliteDifficultZombieCount);
                break;
        }
    }

    private void ChangeDifficulty(int zombieCount)
    {
        if(CurrentlyHoardEventActive)
        {
            return;
        }

        if (zombieManager != null)
        {
            zombieManager.MaxZombieCount = zombieCount;
        }
    }

    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Ultra,
        Expert,
        HyperMegaUltraDeluxeMaxExtremeEliteDifficult
    }
}
