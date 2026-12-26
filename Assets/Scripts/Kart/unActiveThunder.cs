using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class unActiveThunder : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(turnSelfOff());
    }

    IEnumerator turnSelfOff()
    {
        yield return new WaitForSeconds(1.5f);
        this.gameObject.SetActive(false);
    }
}
