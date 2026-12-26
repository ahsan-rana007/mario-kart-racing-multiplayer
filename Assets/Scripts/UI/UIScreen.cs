using Fusion;
using Managers;
using UnityEngine;

public class UIScreen : MonoBehaviour
{
	public bool isModal = false;
	[SerializeField] private UIScreen previousScreen = null;

	public static UIScreen activeScreen;

    // Class Methods
  
    public static void Focus(UIScreen screen)
	{
		if (screen == activeScreen)
			return;

		if(activeScreen)
			activeScreen.Defocus();
		screen.previousScreen = activeScreen;
		activeScreen = screen;
		screen.Focus();
	}

	public static void BackToInitial()
	{
		activeScreen?.BackTo(null);
	}

	// Instance Methods

	public void FocusScreen(UIScreen screen)
	{
		Focus(screen);
	}

	private void Focus()
	{
		if(gameObject)
			gameObject.SetActive(true);
	}

	private void Defocus()
	{
		if(gameObject)
			gameObject.SetActive(false);
	}

	public void Back()
	{
		if (previousScreen)
		{		
			Defocus();
			activeScreen = previousScreen;
			activeScreen.Focus();
			previousScreen = null;
		}
	}



	public void KartConfirm()
	{
		if (LevelManager.Instance._gameLauncher._gameMode != GameMode.Single)
		{
			Back();
		}
		else
		{
			GameObject.Find("AudioBackground").GetComponent<AudioSource>().enabled = false;
			ReadyUpListener();
		}		
	}


    private void ReadyUpListener()
    {
        var local = RoomPlayer.Local;
        if (local && local.Object && local.Object.IsValid)
        {
            local.RPC_ChangeReadyState(!local.IsReady);
        }
    }
    public void BackTo(UIScreen screen)
	{
		while (activeScreen!=null && activeScreen.previousScreen!=null && activeScreen != screen)
			activeScreen.Back();
	}

	public void splitScreen(int given)
	{
		GameData.splitScreen = given;
	}

    public void steeringOn()
    {
		GameData.gyroControls = 0;
    }

    public void gyroOn()
    {
		GameData.gyroControls = 1;
    }
}