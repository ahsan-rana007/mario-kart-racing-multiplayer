using FusionExamples.Utility;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ResourceManager : MonoBehaviour
{
	public GameUI hudPrefab;
	public NicknameUI nicknameCanvasPrefab;
	public KartDefinition[] kartDefinitions;
	public NitroDefinition[] nitroDefinitions;
	public GameType[] gameTypes;
	public TrackDefinition[] tracks;
	//public Powerup[] powerups;
	public List<Powerup> powerups = new List<Powerup>();
	public Powerup noPowerup;
	public Powerup tempThunder;

	public static ResourceManager Instance => Singleton<ResourceManager>.Instance;

	private void Awake()
	{
		DontDestroyOnLoad(gameObject);

		//for adding thunderbolt in start of the resource manager
		if(GameData.thunderCheck == 1)
		{
			int tempCheck = 0;
			 for(int i=0; i<powerups.Count; i++)
			 {
				if (powerups[i] == tempThunder)
				{
					tempCheck++;
				}
			 }
			 if(tempCheck == 0) 
			{
				 powerups.Add(tempThunder);
			}
		}
	}
}
