using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class GameManagerA : MonoBehaviour
{
    public GameObject[] nitroButtons = new GameObject[3];
    public float[] activeTimeNosLevel = new float[3];
    public float[] nitroTiers = new float[3];
    public float NitroTime;
    public GameObject[] hudsSplitScreen = new GameObject[2];
    public GameObject[] gyroControls;
    public GameObject[] steeringControls;


    private void Awake()
    {
        for(int i=0; i<nitroButtons.Length; i++)
        {
            if(i==GameData.getNosLevel())
            {
                nitroButtons[i].SetActive(true);
            }
        }

        if(GameData.gyroControls == 0)
        {
            for (int i = 0; i < gyroControls.Length; i++)
            {
                gyroControls[i].SetActive(false);
                steeringControls[i].SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < gyroControls.Length; i++)
            {
                gyroControls[i].SetActive(true);
                steeringControls[i].SetActive(false);
            }
        }
        

        //for adding thunderbolt in start of the resource manager
        if (GameData.thunderCheck == 1)
        {
            int tempCheck = 0;
            for (int i = 0; i < ResourceManager.Instance.powerups.Count; i++)
            {
                if (ResourceManager.Instance.powerups[i] == ResourceManager.Instance.tempThunder)
                {
                    tempCheck++;
                }
            }
            if (tempCheck == 0)
            {
                ResourceManager.Instance.powerups.Add(ResourceManager.Instance.tempThunder);
            }
        }
    }


    private void Update()
    {
        int temp = GameData.getNosLevel();
        for(int i=0; i<nitroButtons.Length; i++)
        {
            if(i != temp)
            {
                nitroButtons[i].SetActive(false);
            }
        }
    }
    
    public void NitroButtonPressed(int tier)
    {
        if (tier == 1)
        {
            NitroTime = 1;
            StartCoroutine(resetValueAfterTime(nitroTiers[0]));
            int temp = GameData.getNosLevel();

            // here the time needs to be updated and the right button needs to be passed according to the level of the nitro
            StartCoroutine(appearNitroButton(activeTimeNosLevel[temp], nitroButtons[temp]));
        }
        if (tier == 2)
        {
            NitroTime = 1;
            StartCoroutine(resetValueAfterTime(nitroTiers[1]));
            int temp = GameData.getNosLevel();

            // here the time needs to be updated and the right button needs to be passed according to the level of the nitro
            StartCoroutine(appearNitroButton(activeTimeNosLevel[temp], nitroButtons[temp]));
        }
        if (tier == 3)
        {
            NitroTime = 1;
            StartCoroutine(resetValueAfterTime(nitroTiers[2]));
            int temp = GameData.getNosLevel();

            // here the time needs to be updated and the right button needs to be passed according to the level of the nitro
            StartCoroutine(appearNitroButton(activeTimeNosLevel[temp], nitroButtons[temp]));
        }
    }

    IEnumerator resetValueAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        NitroTime = 0;
        GameData.nitroCheck = true;
    }

    IEnumerator appearNitroButton(float time, GameObject button)
    {
        yield return new WaitForSeconds(time);
        button.SetActive(true);
    }

}
