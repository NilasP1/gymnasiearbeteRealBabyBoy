using System.Collections;
using System;
using UnityEngine;
using System.Collections.Generic;

public class DifficultyControler : MonoBehaviour
{
    [SerializeField] private ZombieManager zombieManager;
    [SerializeField] private Difficulty currentDifficulty;

    [SerializeField] private int EasyZombieCount = 5;
    [SerializeField] private int NormaZombieCount = 10;
    [SerializeField] private int HardZombieCount = 20;
    [SerializeField] private int UltraZombieCount = 30;
    [SerializeField] private int expertZombieCount = 50;
    [SerializeField] private int HyperMegaUltraDeluxeMaxExtremeEliteDifficultZombieCount = 100;

    [SerializeField] private Collider EasyZone;
    [SerializeField] private Collider NormalZone;
    [SerializeField] private Collider HardZone;
    [SerializeField] private Collider UltraZone;
    [SerializeField] private Collider ExpertZone;
    [SerializeField] private Collider HyperMegaUltraDeluxeMaxExtremeEliteDifficultZone;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                zombieManager.MaxZombieCount = EasyZombieCount;
                break;
            case Difficulty.Normal:
                zombieManager.MaxZombieCount = NormaZombieCount;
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
