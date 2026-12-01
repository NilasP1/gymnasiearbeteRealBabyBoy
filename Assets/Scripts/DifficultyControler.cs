using System.Collections;
using System;
using UnityEngine;
using System.Collections.Generic;

public class DifficultyControler : MonoBehaviour
{
    [SerializeField] private ZombieManager zombieManager;
    [SerializeField] private Difficulty currentDifficulty;

    [SerializeField] private int EasyZombieCount = 5;
    [SerializeField] private int NormalZombieCount = 10;
    [SerializeField] private int HardZombieCount = 20;
    [SerializeField] private int UltraZombieCount = 30;
    [SerializeField] private int expertZombieCount = 50;
    [SerializeField] private int HyperMegaUltraDeluxeMaxExtremeEliteDifficultZombieCount = 100;

    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;

        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                zombieManager.MaxZombieCount = EasyZombieCount;
                break;
            case Difficulty.Normal:
                zombieManager.MaxZombieCount = NormalZombieCount;
                break;
            case Difficulty.Hard:
                zombieManager.MaxZombieCount = HardZombieCount;
                break;
            case Difficulty.Ultra:
                zombieManager.MaxZombieCount = UltraZombieCount;
                break;
            case Difficulty.Expert:
                zombieManager.MaxZombieCount = expertZombieCount;
                break;
            case Difficulty.HyperMegaUltraDeluxeMaxExtremeEliteDifficult:
                zombieManager.MaxZombieCount = HyperMegaUltraDeluxeMaxExtremeEliteDifficultZombieCount;
                break;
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
