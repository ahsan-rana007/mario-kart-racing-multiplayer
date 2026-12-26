using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarHandlerAI : MonoBehaviour
{
    public int currentCheckPoint = 0;
    public int currentLap = 0;

   

    public float time = 3f;
    public float spinPower = 3f;
    bool win = false;
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.GetComponent<FinishLine>())
        {

            if (currentCheckPoint > 0) currentLap++;
            if (currentLap >= 3&&!win)
            {
                GetComponent<RCC_CarControllerV3>().canControl = false;
                win = true;
                currentCheckPoint = 0;
                GamePlayHandlerOffline.Instance.playerPassed++;
            }
            else 
            {
                currentCheckPoint = 0;
            }
        }
        else if (other.gameObject.GetComponent<Checkpoint>())
        {
            currentCheckPoint++;


        }
        else if (other.gameObject.GetComponent<BananaPowerup>())
        {
            SetBananaPower();
        }
       

    }


    public void SetBananaPower()
    {
        StartCoroutine(SetBnanaPower());
    }

    IEnumerator SetBnanaPower()
    {
        GetComponent<RCC_CarControllerV3>().canControl = false;
        float defaultTime = time;
        while (time > 0)
        {
            yield return null;
            time -= Time.deltaTime;
            Quaternion rot = this.transform.rotation;
            rot.y += spinPower * Time.deltaTime;
            this.transform.rotation = rot;
        }
        time = defaultTime;
        GetComponent<RCC_CarControllerV3>().canControl = true;
    }
}
