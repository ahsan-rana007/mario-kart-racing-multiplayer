using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarHandler : MonoBehaviour
{
    public int currentCheckPoint = 0;
    public int currentLap = 0;
    GameObject curCheck;

    public GameObject shootPos;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag== "ChechPoint")
        {
            if(currentCheckPoint == other.gameObject.GetComponent<Checkpoint>().index)
            {
                curCheck = other.gameObject;
                if(other.gameObject.GetComponent<FinishLine>())
                {
                    currentCheckPoint=0;
                    currentLap++;
                
                    if (currentLap>=3)
                    {
                      
                    }
                }
                else
                {
                    currentCheckPoint++;
                }
                
                
               
            }
        }
        else if (other.gameObject.tag == "down")
        {
            if(curCheck!=null)GamePlayHandlerOffline.Instance.ResetCar(this.gameObject, curCheck);
            else
            {
                //GamePlayHandlerOffline.Instance.ResetCar(this.gameObject, GamePlayHandlerOffline.Instance.startPlace);
            }
        }
        else if (other.gameObject.tag == "coin")
        {
            Destroy(other.gameObject);
        }
        else if(other.gameObject.tag == "item")
        {

            
                

            StartCoroutine(GActivator(other.gameObject));
            other.gameObject.SetActive(false);
        }
        else if(other.gameObject.tag == "sboost")
        {
        
            this.gameObject.GetComponent<RCC_CarControllerV3>().booset = 1f;
            CancelInvoke("StopBoost");

            Invoke("StopBoost", 10f);
        }
    }

    IEnumerator GActivator(GameObject g)
    {
        yield return new WaitForSeconds(15f);
        g.SetActive(true);
    }
    public void StopBoost()
    {
    
        this.gameObject.GetComponent<RCC_CarControllerV3>().booset = 0f;
    }
    public void shootBanana()
    {
        //GameObject b = Instantiate(GamePlayHandlerOffline.Instance.banana, shootPos.transform.position, shootPos.transform.rotation);
        //Vector3 shootSide = shootPos.transform.forward;
        //shootSide.x = 0f;
       
        //b.GetComponent<Rigidbody>().velocity = shootPos.transform.forward * GamePlayHandlerOffline.Instance.shootPower;
    }
}
