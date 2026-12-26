using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class multiCamHold : MonoBehaviour
{
    public static multiCamHold instance;
    public Camera player1;
    public Camera player2;
    public GameObject[] karts;
    public Transform position1;
    public GameObject aiMod;

    public GameObject[] splitModeObjActive;
    public GameObject[] splitModeObjUnactive;
    public GameObject tempHolder;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (GameData.splitScreen == 1)
        {
            //GameObject player2Kart = Instantiate(karts[GameData.player2Selection], new Vector3(position1.position.x, position1.position.y, position1.position.z), Quaternion.identity);
            //player2Kart.GetComponent<KartCamera>().player2 = true;
            //player2Kart.GetComponent<KartCamera>().player1 = false;
            //player2Kart.transform.rotation = Quaternion.Euler(new Vector3(0, -36.34f, 0));

            foreach (var obj in splitModeObjActive)
            {
                obj.SetActive(true);
            }
            foreach (var obj in splitModeObjUnactive)
            {
                obj.SetActive(false);
            }
        }
        if (GameData.splitScreen == 0)
        {
            foreach (var obj in splitModeObjActive)
            {
                obj.SetActive(false);
            }
            foreach (var obj in splitModeObjUnactive)
            {
                obj.SetActive(true);
            }
        }
        //StartCoroutine(startUp());
    }

    IEnumerator startUp()
    {
        yield return new WaitForSeconds(3f);
        if (GameData.splitScreen == 1)
        {
            GameObject player2Kart = Instantiate(karts[GameData.player1Selection], new Vector3(position1.position.x, position1.position.y, position1.position.z), Quaternion.identity);
            player2Kart.GetComponent<KartCamera>().player2 = true;
            player2Kart.GetComponent<KartCamera>().player1 = false;
            player2Kart.transform.rotation = Quaternion.Euler(new Vector3(0, -36.34f, 0));

            foreach (var obj in splitModeObjActive)
            {
                obj.SetActive(true);
            }
            foreach (var obj in splitModeObjUnactive)
            {
                obj.SetActive(false);
            }
        }
        if (GameData.splitScreen == 0)
        {
            foreach (var obj in splitModeObjActive)
            {
                obj.SetActive(false);
            }
            foreach (var obj in splitModeObjUnactive)
            {
                obj.SetActive(true);
            }
        }
    }

    private void Update()
    {
        if(GameData.splitScreen ==1)
        {
            aiMod.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        if(Time.timeSinceLevelLoad >0.5f)
        {
            if (tempHolder == null)
            {
                GameObject temp = FindObjectOfType<KartCamera>().gameObject;
                if (temp.GetComponent<KartCamera>().player2)
                {
                    tempHolder = temp;
                }
            }

            if (tempHolder != null)
            {
                tempHolder.GetComponent<KartCamera>().ControlCamera(player2);
            }
        }
        
    }


}
