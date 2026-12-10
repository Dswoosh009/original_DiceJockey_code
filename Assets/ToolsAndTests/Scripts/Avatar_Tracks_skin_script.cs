using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Avatar_Tracks_skin_script : MonoBehaviour
{   
    public GameObject avatars_locked1, avatars_locked2, avatars_locked3, less_coin_panel;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
       // Invoke("horse_sticker_update_start", 6);
    }  
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetInt("tracks_skin_selected", aa);       
        horse_sticker_update();
    }
    public bool granted = false;
    public GameObject permission_panel;
    public TMP_Text selling_price;
    public void accepted_buy()
    {
        granted = true;
        permission_panel.SetActive(false);
        avatr_locked(PlayerPrefs.GetInt("clicked_locked_btn"));
    }
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            horse_sticker_update_start();
        }
    }
        public void not_accepted_buy()
    {
        granted = false;
        permission_panel.SetActive(false);
    }
    public void avatr_locked(int lockd)
    {
     
        if (lockd == 1 && PlayerPrefs.GetInt("kiosk") >= 600)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "600".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("tracks_skin_selected", 1);
                PlayerPrefs.SetInt("Unlocked_tracks_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 600);
                PlayerPrefs.SetInt("achievements" + 19, 1);//achievement 20
                horse_sticker_update();
            }
        }
        else if (lockd == 2 && PlayerPrefs.GetInt("kiosk") >= 800)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "800".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("tracks_skin_selected", 2);
                PlayerPrefs.SetInt("Unlocked_tracks_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 800);
                PlayerPrefs.SetInt("achievements" + 19, 1);//achievement 20
                horse_sticker_update();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("kiosk") >= 1000)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "1000".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("tracks_skin_selected", 3);
                PlayerPrefs.SetInt("Unlocked_tracks_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 1000);
                PlayerPrefs.SetInt("achievements" + 19, 1);//achievement 20
                horse_sticker_update();
            }
        } 
        else
        {
            less_coin_panel.SetActive(true);
        }
    }
   public void horse_sticker_update()
    {        
            if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 1.ToString()) == 1)
            {           
               avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(true);
               avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(true);
               avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(false);
               avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else
            {
                avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(true);
            }
            if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 2.ToString()) == 1)
            {
                avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else
            {
                avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(true);
            }
            if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 3.ToString()) == 1)
            {
                avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else
            {
                avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(true);
            }
            if (PlayerPrefs.GetInt("tracks_skin_selected")== 1)
            {
                avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("tracks_skin_selected") == 2)
            {
                avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("tracks_skin_selected") == 3)
            {
                avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    void horse_sticker_update_start()
    {
        if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 1.ToString()) == 1)
        {
            avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(true);
            avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(true);
            avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else
        {
            avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(true);
        }
        if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 2.ToString()) == 1)
        {
            avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(true);
            avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(true);
            avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else
        {
            avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(true);
        }
        if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 3.ToString()) == 1)
        {
            avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(true);
            avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(true);
            avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else
        {
            avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(true);
        }
        if (PlayerPrefs.GetInt("tracks_skin_selected") == 1)
        {
            avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("tracks_skin_selected") == 2)
        {
            avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("tracks_skin_selected") == 3)
        {
            avatars_locked3.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked3.transform.GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked3.transform.GetChild(4).transform.gameObject.SetActive(false);
        }       
    }
    public void less_coin_panel_close()
    {
        less_coin_panel.SetActive(false);
    }   
}