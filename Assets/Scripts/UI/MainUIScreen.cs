using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainUIScreen : MonoBehaviour
{
    public TextMeshProUGUI text;
    void Awake()
    {
        UIScreen.Focus(GetComponent<UIScreen>());
    }

    private void Update()
    {
        //text.text = ClientInfo.Username.ToString();
    }
}
