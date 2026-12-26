using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KartSelectUI : MonoBehaviour
{
	public Image speedStatBar;
	public Image accelStatBar;
	public Image turnStatBar;
	public bool player1;
	public bool player2;

	private void OnEnable() {
		if(GameData.splitScreen ==0)
		{
            SelectKart(ClientInfo.KartId);
        }
        SelectKart(ClientInfo.KartId);

    }

    public void SelectKart(int kartIndex)
	{
		if(GameData.splitScreen == 0 )
		{
            ClientInfo.KartId = kartIndex;
            if (SpotlightGroup.Search("Kart Display", out SpotlightGroup spotlight)) spotlight.FocusIndex(kartIndex);
            ApplyStats();

            if (RoomPlayer.Local != null)
            {
                RoomPlayer.Local.RPC_SetKartId(kartIndex);
            }
        }
        else
        {
            if (player1)
            {
                GameData.player1Selection = kartIndex;
                if (SpotlightGroup.Search("Kart Display", out SpotlightGroup spotlight)) spotlight.FocusIndex(kartIndex);
                ApplyStats(kartIndex);

            }
            if (player2)
            {
                ClientInfo.KartId = kartIndex;
                if (SpotlightGroup.Search("Kart Display", out SpotlightGroup spotlight)) spotlight.FocusIndex(kartIndex);
                ApplyStats();

                if (RoomPlayer.Local != null)
                {
                    RoomPlayer.Local.RPC_SetKartId(kartIndex);
                }

            }
        }

    }

	private void ApplyStats()
	{
		KartDefinition def = ResourceManager.Instance.kartDefinitions[ClientInfo.KartId];
		speedStatBar.fillAmount = def.SpeedStat;
		accelStatBar.fillAmount = def.AccelStat;
		turnStatBar.fillAmount = def.TurnStat;
	}

    private void ApplyStats(int kartIndex)
    {
        KartDefinition def = ResourceManager.Instance.kartDefinitions[kartIndex];
        speedStatBar.fillAmount = def.SpeedStat;
        accelStatBar.fillAmount = def.AccelStat;
        turnStatBar.fillAmount = def.TurnStat;
    }
}
