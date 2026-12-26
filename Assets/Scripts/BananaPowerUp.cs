using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BananaPowerUp : MonoBehaviour
{
    public float life;
    private void Start()
    {
        Destroy(this.gameObject, life);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<CarHandlerAI>())
        {
            collision.gameObject.GetComponent<CarHandlerAI>().SetBananaPower();
            Destroy(this.gameObject);
        }
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<CarHandlerAI>())
        {
            other.gameObject.GetComponent<CarHandlerAI>().SetBananaPower();
            Destroy(this.gameObject);
        }
    }
}
