using System;
using Fusion;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
	public static event Action<GameManager> OnLobbyDetailsUpdated;

	[SerializeField, Layer] private int groundLayer;
	public static int GroundLayer => Instance.groundLayer;
	[SerializeField, Layer] private int kartLayer;
	public static int KartLayer => Instance.kartLayer;


	public new Camera camera;
	private ICameraController cameraController;

	public GameType GameType => ResourceManager.Instance.gameTypes[GameTypeId];

	public static Track CurrentTrack { get; private set; }
	public static bool IsPlaying => CurrentTrack != null;

	public static GameManager Instance { get; private set; }
	public static GameManager instance;

	public string TrackName => ResourceManager.Instance.tracks[TrackId].trackName;
	public string ModeName => ResourceManager.Instance.gameTypes[GameTypeId].modeName;

	public bool player1GM;
	public bool player2GM;

	[Networked(OnChanged = nameof(OnLobbyDetailsChangedCallback))] public NetworkString<_32> LobbyName { get; set; }
	[Networked(OnChanged = nameof(OnLobbyDetailsChangedCallback))] public int TrackId { get; set; }
	[Networked(OnChanged = nameof(OnLobbyDetailsChangedCallback))] public int GameTypeId { get; set; }
	[Networked(OnChanged = nameof(OnLobbyDetailsChangedCallback))] public int MaxUsers { get; set; }

	private static void OnLobbyDetailsChangedCallback(Changed<GameManager> changed)
	{
		OnLobbyDetailsUpdated?.Invoke(changed.Behaviour);
	}

	private void Awake()
	{
		if (Instance)
		{
			Destroy(gameObject);
			return;
		}
		Instance = this;
		DontDestroyOnLoad(gameObject);
		instance = this;
	}

	public override void Spawned()
	{
		base.Spawned();

		if (Object.HasStateAuthority)
		{
			LobbyName = ServerInfo.LobbyName;
			TrackId = ServerInfo.TrackId;
			GameTypeId = ServerInfo.GameMode;
			MaxUsers = ServerInfo.MaxUsers;
		}
	}
	
	private void LateUpdate()
	{
		// this shouldn't really be an interface due to how Unity handle's interface lifecycles (null checks dont work).
		if (cameraController == null) return;
		if (cameraController.Equals(null))
		{
			Debug.LogWarning("Phantom object detected");
			cameraController = null;
			return;
		}

		if(GameData.splitScreen==0)
		{
            if (cameraController.ControlCamera(camera) == false)
                cameraController = null;
        }
		else
		{
			if (player1GM)
			{
				if (cameraController.ControlCamera(multiCamHold.instance.player2) == false)
					cameraController = null;
			}
			if (player2GM)
			{
				if (cameraController.ControlCamera(multiCamHold.instance.player1) == false)
					cameraController = null;
			}
		}

	}
	
	public static void GetCameraControl(ICameraController controller)
	{
		Instance.cameraController = controller;
	}

	public static bool IsCameraControlled => Instance.cameraController != null;

	public static void SetTrack(Track track)
	{
		CurrentTrack = track;
	}
}