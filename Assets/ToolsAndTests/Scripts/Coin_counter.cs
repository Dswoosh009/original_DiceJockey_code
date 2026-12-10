using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Coin_counter : MonoBehaviour
{
    public GameObject buy_coin;
    void Start()
    {
        if (PlayerPrefs.GetInt("DDDD") == 0)
        {
           // PlayerPrefs.SetInt("Coins", 9000);
           //// PlayerPrefs.SetInt("kiosk", 9000);
           // PlayerPrefs.SetInt("DDDD", 1);
        }
    
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.GetComponent<TMP_Text>().text = PlayerPrefs.GetInt("Coins").ToString();

    }
    public void buypanel_fun_COIN()
    {
        buy_coin.SetActive(true);
    }
}
