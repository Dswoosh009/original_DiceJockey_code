using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class playerstats : MonoBehaviour
{
  
    public TMP_Text alltime_winning,coin_wallet,total_trophies,rank,total_played,multiplayer_played;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
      ///  Invoke("statics_updation", 4);      
    }   
   public void statics_updation()
    {
        alltime_winning.text = PlayerPrefs.GetInt("all_time_Coins").ToString();
        coin_wallet.text = (PlayerPrefs.GetFloat("totalsinglegameswin") + PlayerPrefs.GetFloat("totalMultiplayergamesplayedwin")).ToString();
        total_trophies.text = PlayerPrefs.GetInt("total_trophies_win").ToString();
        rank.text = "ELITE".ToString();
        // rank.text = (PlayerPrefs.GetFloat("totalsinglegameswin") + PlayerPrefs.GetFloat("totalMultiplayergamesplayedwin")).ToString();
        total_played.text = (PlayerPrefs.GetFloat("totalsinglegamesplayed") + PlayerPrefs.GetFloat("totalMultiplayergamesplayed")).ToString();
        multiplayer_played.text = PlayerPrefs.GetFloat("totalMultiplayergamesplayed").ToString();
       
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            statics_updation();
        }
        if (PlayerPrefs.GetString("statsupdates") == "yes")
        {
            statics_updation();
            PlayerPrefs.SetString("statsupdates", "no");        
        }
    }
}
