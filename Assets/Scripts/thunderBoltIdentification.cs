using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class thunderBoltIdentification : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<KartController>() )
        {
            bool temp = other.gameObject.GetComponent<KartController>().IsSpinout;
            temp = true;

            GameObject tempObj = other.gameObject.transform.GetChild(3).gameObject;
            tempObj.SetActive(true);

            StartCoroutine(offElectric(tempObj));
            StartCoroutine(spinOutOff(temp));
        }
        if (other.gameObject.GetComponent<CarHandlerAI>() )
        {
            other.gameObject.GetComponent<CarHandlerAI>().SetBananaPower();
            GameObject temp = other.gameObject.transform.GetChild(4).gameObject;
            temp.SetActive(true);
            StartCoroutine(offElectric(temp));
        }
    }

    IEnumerator offElectric(GameObject data)
    {
        yield return new WaitForSeconds(2f);
        data.SetActive(false);
    }

    IEnumerator spinOutOff(bool data)
    {
        yield return new WaitForSeconds(2f);
        data = false;
    }

}
