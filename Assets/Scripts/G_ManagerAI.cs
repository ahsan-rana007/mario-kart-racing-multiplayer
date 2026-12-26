using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class G_ManagerAI : MonoBehaviour
{
    public static G_ManagerAI Instance;
    public bool isAI = false;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(G_ManagerAI.Instance.gameObject);
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
