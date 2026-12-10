using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class kiock_currency : MonoBehaviour
{
    public GameObject buy_currency;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.GetComponent<TMP_Text>().text = PlayerPrefs.GetInt("kiosk").ToString();
        
    }
  
    public void buypanel_fun_CURRENCY()
    {
        buy_currency.SetActive(true);
    }
}
