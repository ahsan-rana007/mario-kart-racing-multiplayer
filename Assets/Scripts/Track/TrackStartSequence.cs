using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackStartSequence : MonoBehaviour {
    public Action OnComplete;
    public float duration;
    public AudioClip sequenceAudio;

    private AudioSource _audioSource;
    [SerializeField] GameObject AI_Object;
    public RCC_CarControllerV3[] aiCars;
    public void StartSequence() {
        if(GameData.splitScreen ==0)
        StartCoroutine(PlaySequence());
    }

    public IEnumerator PlaySequence()
    {
        if (G_ManagerAI.Instance.isAI)
        {
            AI_Object.SetActive(true);
        }
        if (sequenceAudio != null)
        {
            if (_audioSource == null)
                _audioSource = new GameObject("Start Track Sequence Audio").AddComponent<AudioSource>();

            _audioSource.clip = sequenceAudio;
            _audioSource.Play();

            Destroy(_audioSource.gameObject, _audioSource.clip.length);
        }

        yield return new WaitForSeconds(duration);
        
        
        OnComplete?.Invoke();
       ActivateAI();
    }
    public void ActivateAI()
    {
        if (G_ManagerAI.Instance.isAI)
        {
            foreach (RCC_CarControllerV3 var in aiCars)
            {
                var.canControl = true;
            }
        }
    }
}
