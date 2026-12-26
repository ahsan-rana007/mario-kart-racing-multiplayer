using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIKartSelect : MonoBehaviour, ISelectHandler, IPointerEnterHandler/*, IPointerClickHandler*/
{
    private Button btn;
	private void Awake()
	{
		if (TryGetComponent(out btn))
		{
			btn.onClick.AddListener(() => AudioManager.Play("KartSelectButtonUI", AudioManager.MixerTarget.UI));
		}
	}
	//public void OnPointerClick(PointerEventData eventData)
	//{
	//	AudioManager.Play("KartSelectButtonUI", AudioManager.MixerTarget.UI);
	//}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!btn || btn.interactable)
			AudioManager.Play("hoverUI", AudioManager.MixerTarget.UI);
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (eventData is PointerEventData) return;

		if (!btn || btn.interactable)
			AudioManager.Play("hoverUI", AudioManager.MixerTarget.UI);
	}
}
