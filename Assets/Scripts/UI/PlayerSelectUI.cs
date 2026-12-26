using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EasyUI.Toast;
using Fusion;

public class PlayerSelectUI : MonoBehaviour
{
	public List<GameObject> locks= new List<GameObject>();
	public List<int> prices= new List<int>();
	public Text text;

	private void OnEnable() {
		SelectKart(GameData.selectedPlayer);
	}

    private void Update()
    {
        GameData.totalCoins = GameData.getCoin();
		text.text = GameData.totalCoins.ToString();

		if(GameData.lockSystemPlayer1==1)
		{
			locks[0].SetActive(false);
		}
        if (GameData.lockSystemPlayer2 == 1)
        {
            locks[1].SetActive(false);
        }
        if (GameData.lockSystemPlayer3 == 1)
        {
            locks[2].SetActive(false);
        }
        if (GameData.lockSystemPlayer4 == 1)
        {
            locks[3].SetActive(false);
        }
	if (GameData.lockSystemPlayer5 == 1)
        {
            locks[3].SetActive(false);
        }
	if (GameData.lockSystemPlayer6 == 1)
        {
            locks[3].SetActive(false);
        }

    }

    public void SelectKart(int kartIndex)
	{
		//ClientInfo.KartId = kartIndex;
        if (SpotlightGroup.Search("Player Display", out SpotlightGroup spotlight)) spotlight.FocusIndex(kartIndex);
		GameData.selectedPlayer = kartIndex;
	}

	public void playerBuy(int given)
	{
		if(GameData.totalCoins>= prices[given])
		{
            GameData.totalCoins = GameData.getCoin();
            GameData.totalCoins -= prices[given];
            GameData.setCoin(GameData.totalCoins);
			locks[given].SetActive(false);
            switch (given)
            {
                case 0: GameData.lockSystemPlayer1 = 1; break;

                case 1: GameData.lockSystemPlayer2 = 1; break;

                case 2: GameData.lockSystemPlayer3 = 1; break;

                case 3: GameData.lockSystemPlayer4 = 1; break;

		case 4: GameData.lockSystemPlayer5 = 1; break;

		case 5: GameData.lockSystemPlayer6 = 1; break;

            }
        }
		else
		{
			Toast.Show("Not enough coins!");
		}

		
	}
}
