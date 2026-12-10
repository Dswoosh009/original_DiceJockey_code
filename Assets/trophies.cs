using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class trophies : MonoBehaviour
{
    public TMP_Text gold, silver, bronze,TOTAL_trophywin;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;

    }
   public void trophies_calling()
    {
        gold.text = PlayerPrefs.GetInt("tropy_gold").ToString();
        silver.text = PlayerPrefs.GetInt("tropy_silver").ToString();
        bronze.text = PlayerPrefs.GetInt("tropy_bronze").ToString();
        PlayerPrefs.SetInt("total_trophies_win", PlayerPrefs.GetInt("tropy_gold") + PlayerPrefs.GetInt("tropy_silver") + PlayerPrefs.GetInt("tropy_bronze"));
        TOTAL_trophywin.text = PlayerPrefs.GetInt("total_trophies_win").ToString();
        
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            trophies_calling();
        }
    }
}
