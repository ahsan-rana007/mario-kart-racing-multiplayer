using System.Collections;
using System.Collections.Generic;
using Fusion;
using FusionExamples.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Managers
{
	public class LevelManager : NetworkSceneManagerBase
	{
		public const int LAUNCH_SCENE = 0;
		public const int LOBBY_SCENE = 1;
		
		[SerializeField] private UIScreen _dummyScreen;
		[SerializeField] private UIScreen _lobbyScreen;
		[SerializeField] private CanvasFader fader;
		public GameLauncher _gameLauncher;
		public static LevelManager Instance => Singleton<LevelManager>.Instance;
		
		public static void LoadMenu()
		{
			Instance.Runner.SetActiveScene(LOBBY_SCENE);
		}

		public static void LoadTrack(int sceneIndex)
		{
			Instance.Runner.SetActiveScene(sceneIndex);
		}
		
		protected override IEnumerator SwitchScene(SceneRef prevScene, SceneRef newScene, FinishedLoadingDelegate finished)
		{
			Debug.Log($"Loading scene {newScene}");

			PreLoadScene(newScene);

			List<NetworkObject> sceneObjects = new List<NetworkObject>();

			if (newScene >= LOBBY_SCENE)
			{
				yield return SceneManager.LoadSceneAsync(newScene, LoadSceneMode.Single);
				Scene loadedScene = SceneManager.GetSceneByBuildIndex(newScene);
				Debug.Log($"Loaded scene {newScene}: {loadedScene}");
				sceneObjects = FindNetworkObjects(loadedScene, disable: false);
			}

			finished(sceneObjects);

			// Delay one frame, so we're sure level objects has spawned locally
			yield return null;

			// Now we can safely spawn karts
			if (GameManager.CurrentTrack != null && newScene>LOBBY_SCENE)
			{
				if (Runner.GameMode == GameMode.Host|| Runner.GameMode == GameMode.Single)
				{
					foreach (var player in RoomPlayer.Players)
					{
                        player.GameState = RoomPlayer.EGameState.GameCutscene;
                        GameManager.CurrentTrack.SpawnPlayer(Runner, player);					
					}
				}
			}

			PostLoadScene();
		}

		private void PreLoadScene(int scene)
		{
			if (scene > LOBBY_SCENE)
			{
				// Show an empty dummy UI screen - this will stay on during the game so that the game has a place in the navigation stack. Without this, Back() will break
				Debug.Log("Showing Dummy");
				UIScreen.Focus(_dummyScreen);
			}
			else if(scene==LOBBY_SCENE)
			{
				foreach (RoomPlayer player in RoomPlayer.Players)
				{
					player.IsReady = false;
				}
				UIScreen.activeScreen.BackTo(_lobbyScreen);
			}
			else
			{
				UIScreen.BackToInitial();
			}
			fader.gameObject.SetActive(true);
			fader.FadeIn();
		}
	
		private void PostLoadScene()
		{
			

            fader.FadeOut();

		}
		public int mapSelected = 0;
		public Image selectIconMap;
		public Sprite[] selectIconsMap;
		public void SelectMap(int map)
		{
			selectIconMap.sprite = selectIconsMap[map];
			mapSelected = map;
		}
		public void LoadOffline(int num)
		{
            PlayerPrefs.SetInt("pl", num);
			PlayerPrefs.Save();
            SceneManager.LoadScene($"AI{mapSelected}");
			Destroy(ResourceManager.Instance.gameObject);
			Destroy(AudioManager.Instance.gameObject);
			Destroy(this.gameObject);
		}
	}
}