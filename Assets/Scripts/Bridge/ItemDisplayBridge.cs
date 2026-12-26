using System.Collections;
using UnityEngine;
using ArrayUtility;

public class ItemDisplayBridge : MonoBehaviour
{
	[SerializeField] private GameUI hud;

	public void PlaySpinTickSound()
	{
		AudioManager.Play("tickItemUI", AudioManager.MixerTarget.UI);
	}

	public void GetRandomIcon()
	{
		int randN = Random.Range(0, ResourceManager.Instance.powerups.Count);
		hud.SetPickupDisplay(ResourceManager.Instance.powerups[randN]);
	}
}