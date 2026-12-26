using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePlayHandlerOffline : MonoBehaviour
{
    public static GamePlayHandlerOffline Instance;

    public int playerPassed;


    private void Awake()
    {
        Instance = this;
    }




    public void ResetCar(GameObject car,GameObject checkPoint)
    {
        car.SetActive(false);
        car.transform.position = checkPoint.transform.position;
        car.transform.rotation = checkPoint.transform.rotation;
        car.SetActive(true);
    }

   
}
