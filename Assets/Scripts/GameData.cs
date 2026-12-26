using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData 
{
    public static int totalCoins;
    public static int nitroTierLevel;               //0 for first level, 1 for second level and 2 for 3rd level

    public static int unlockedNitroLevel;
    public static int firstBuyCheck;
    public static bool nitroCheck;

    public static void setCoin(int given)
    {
        PlayerPrefs.SetInt("totalCoin", given);
    }
    public static int getCoin()
    {
        return PlayerPrefs.GetInt("totalCoin");
    }

    public static void setNosLevel(int given)
    {
        PlayerPrefs.SetInt("nosLevel", given);
    }
    public static int getNosLevel()
    {
        return PlayerPrefs.GetInt("nosLevel");
    }


    public static int selectedPlayer
    {
        get => PlayerPrefs.GetInt("playerSelect", 0);
        set => PlayerPrefs.SetInt("playerSelect", value);
    }


    #region
    public static int lockSystemPlayer1
    {
        get => PlayerPrefs.GetInt("lock1", 0);
        set => PlayerPrefs.SetInt("lock1", value);
    }
    public static int lockSystemPlayer2
    {
        get => PlayerPrefs.GetInt("lock2", 0);
        set => PlayerPrefs.SetInt("lock2", value);
    }
    public static int lockSystemPlayer3
    {
        get => PlayerPrefs.GetInt("lock3", 0);
        set => PlayerPrefs.SetInt("lock3", value);
    }
    public static int lockSystemPlayer4
    {
        get => PlayerPrefs.GetInt("lock4", 0);
        set => PlayerPrefs.SetInt("lock4", value);
    }
    public static int lockSystemPlayer5
    {
        get => PlayerPrefs.GetInt("lock5", 0);
        set => PlayerPrefs.SetInt("lock5", value);
    }
    public static int lockSystemPlayer6
    {
        get => PlayerPrefs.GetInt("lock6", 0);
        set => PlayerPrefs.SetInt("lock6", value);
    }

    #endregion


    public static int lock1State
    {
        get => PlayerPrefs.GetInt("lock1S", 0);
        set => PlayerPrefs.SetInt("lock1S", value);
    }
    public static int lock2State
    {
        get => PlayerPrefs.GetInt("lock2S", 0);
        set => PlayerPrefs.SetInt("lock2S", value);
    }
    public static int lock3State
    {
        get => PlayerPrefs.GetInt("lock3S", 0);
        set => PlayerPrefs.SetInt("lock3S", value);
    }
    public static int lock4State
    {
        get => PlayerPrefs.GetInt("lock4S", 0);
        set => PlayerPrefs.SetInt("lock4S", value);
    }
    public static int lock5State
    {
        get => PlayerPrefs.GetInt("lock5S", 0);
        set => PlayerPrefs.SetInt("lock5S", value);
    }

    public static int firstBuy
    {
        get => PlayerPrefs.GetInt("buyCheck", 0);
        set => PlayerPrefs.SetInt("buyCheck", value);
    }



    public static int lockState
    {
        get => PlayerPrefs.GetInt("lockS", 0);
        set => PlayerPrefs.SetInt("lockS", value);
    }

    public static int BuyThunder
    {
        get => PlayerPrefs.GetInt("buyCheckThunder", 0);
        set => PlayerPrefs.SetInt("buyCheckThunder", value);
    }

    public static int thunderCheck
    {
        get => PlayerPrefs.GetInt("checkThunder", 0);
        set => PlayerPrefs.SetInt("checkThunder", value);
    }

    public static int splitScreen
    {
        get => PlayerPrefs.GetInt("splitCheck", 0);
        set => PlayerPrefs.SetInt("splitCheck", value);
    }

    public static int player1Selection
    {
        get => PlayerPrefs.GetInt("player1", 0);
        set => PlayerPrefs.SetInt("player1", value);
    }

    public static int player2Selection
    {
        get => PlayerPrefs.GetInt("player2", 0);
        set => PlayerPrefs.SetInt("player2", value);
    }

    public static int gyroControls
    {
        get => PlayerPrefs.GetInt("gyroCheck", 0);
        set => PlayerPrefs.SetInt("gyroCheck", value);
    }
}
