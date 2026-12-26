using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EasyUI.Toast;

public class NitroSelectUI : MonoBehaviour
{
    public Image duratStatBar;
    public Image recurStatBar;

    public GameObject lock1;
    public GameObject lock2;
    public GameObject lock3;

    public Text coinCounter;

    public int price1;
    public int price2;
    public int price3;

    private void OnEnable()
    {
        if(GameData.firstBuy == 0)
        {
            
            GameData.setNosLevel(20);
        }
        else
        {
            SelectNitro(GameData.getNosLevel());
        }
    }

    private void Update()
    {
        GameData.totalCoins = GameData.getCoin();
        coinCounter.text = GameData.totalCoins.ToString();

        if(GameData.lock1State == 1)
        {
            lock1.SetActive(false);
            GameData.firstBuy = 1;
        }
        if (GameData.lock2State == 1)
        {
            lock2.SetActive(false);
            GameData.firstBuy = 1;
        }
        if (GameData.lock3State == 1)
        {
            lock3.SetActive(false);
            GameData.firstBuy = 1;
        }
    }

    public void SelectNitro(int nitroIndex)
    {
        ClientInfo.nitroId = nitroIndex;
        GameData.setNosLevel(ClientInfo.nitroId);
        //if (SpotlightGroup.Search("Kart Display", out SpotlightGroup spotlight)) spotlight.FocusIndex(nitroIndex);
        ApplyStats();

        if (RoomPlayer.Local != null)
        {
            RoomPlayer.Local.RPC_SetNitroId(nitroIndex);
        }
    }

    private void ApplyStats()
    {
        NitroDefinition def = ResourceManager.Instance.nitroDefinitions[ClientInfo.nitroId];
        duratStatBar.fillAmount = def.AccelStat;
        recurStatBar.fillAmount = def.TurnStat;
    }

    public void level1NosBuy()
    {
        if(GameData.totalCoins>=price1)
        {
            GameData.totalCoins = GameData.getCoin();
            GameData.totalCoins -= price1;
            GameData.setCoin(GameData.totalCoins);
            lock1.SetActive(false);
            GameData.lock1State = 1;
            GameData.firstBuy = 1;
        }
        else
        {
            Toast.Show("Not Enough Coins!");
        }
    }
    public void level2NosBuy()
    {
        if (GameData.totalCoins >= price2)
        {
            GameData.totalCoins = GameData.getCoin();
            GameData.totalCoins -= price2;
            GameData.setCoin(GameData.totalCoins);
            lock2.SetActive(false);
            GameData.lock2State = 1;
            GameData.firstBuy = 1;
        }
        else
        {
            Toast.Show("Not Enough Coins!");
        }
    }
    public void level3NosBuy()
    {
        if (GameData.totalCoins >= price3)
        {
            GameData.totalCoins = GameData.getCoin();
            GameData.totalCoins -= price3;
            GameData.setCoin(GameData.totalCoins);
            lock3.SetActive(false);
            GameData.lock3State = 1;
            GameData.firstBuy = 1;
        }
        else
        {
            Toast.Show("Not Enough Coins!");
        }
    }

}
