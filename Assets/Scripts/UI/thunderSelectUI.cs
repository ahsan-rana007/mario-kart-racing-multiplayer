using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EasyUI.Toast;

public class thunderSelectUI : MonoBehaviour
{

    public GameObject lock1;

    public Text coinCounter;

    public int thunderBuyPrice;

    private void OnEnable()
    {
        if(GameData.BuyThunder == 0)
        {
            GameData.thunderCheck = 20;
        }
        else
        {
            SelectNitro(GameData.thunderCheck);
        }
    }

    private void Update()
    {
        GameData.totalCoins = GameData.getCoin();
        coinCounter.text = GameData.totalCoins.ToString();
        Debug.Log(GameData.getNosLevel());

        if(GameData.lockState == 1)
        {
            lock1.SetActive(false);
            GameData.BuyThunder = 1;
        }
    }

    public void SelectNitro(int nitroIndex)
    {
        //functionality for the button
        GameData.thunderCheck = 1;
    }

    private void ApplyStats()
    {
        NitroDefinition def = ResourceManager.Instance.nitroDefinitions[ClientInfo.nitroId];
    }

    public void level1NosBuy()
    {
        if(GameData.totalCoins>=thunderBuyPrice)
        {
            GameData.totalCoins = GameData.getCoin();
            GameData.totalCoins -= thunderBuyPrice;
            GameData.setCoin(GameData.totalCoins);
            lock1.SetActive(false);
            GameData.lockState = 1;
            GameData.BuyThunder = 1;
        }
        else
        {
            Toast.Show("Not Enough Coins!");
        }
    }

}
