using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Avatar_sticker_skin_script : MonoBehaviour
{
   
    public GameObject avatars_locked1, avatars_locked2, avatars_locked3, less_coin_panel;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
      //  Invoke("horse_sticker_update_start", 5);
    }  
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetInt("sticker_skin_selected", aa);       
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
    public void not_accepted_buy()
    {
        granted = false;
        permission_panel.SetActive(false);
    }
    void Update()
    {
       /// print("MMMMMMMMMMMMMMMMMMMMMMMMMMMMM " + PlayerPrefs.GetInt("achievements" + 3));
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            horse_sticker_update_start();
        }
    }
    public void avatr_locked(int lockd)
    {
       
        if (lockd == 1 && PlayerPrefs.GetInt("kiosk") >= 250)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "250".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("sticker_skin_selected", 1);
                PlayerPrefs.SetInt("Unlocked_sticker_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 250);
                PlayerPrefs.SetInt("achievements" + 20, 1);//achievement 21
                horse_sticker_update();
            }
        }
        else if (lockd == 2 && PlayerPrefs.GetInt("kiosk") >= 350)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "350".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("sticker_skin_selected", 2);
                PlayerPrefs.SetInt("Unlocked_sticker_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 350);
                PlayerPrefs.SetInt("achievements" + 20, 1);//achievement 21
                horse_sticker_update();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("kiosk") >= 450)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "450".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("sticker_skin_selected", 3);
                PlayerPrefs.SetInt("Unlocked_sticker_skin" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 450);
                PlayerPrefs.SetInt("achievements" + 20, 1);//achievement 21
                horse_sticker_update();
            }
        } 
        else
        {
            less_coin_panel.SetActive(true);
        }
    }
    public void horse_sticker_update_achievement()
    {
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 1.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 2.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 3.ToString()) == 1)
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
    }
        public void horse_sticker_update()
    {        
            if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 1.ToString()) == 1)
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
            if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 2.ToString()) == 1)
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
            if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 3.ToString()) == 1)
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
            if (PlayerPrefs.GetInt("sticker_skin_selected")== 1)
            {
                avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("sticker_skin_selected") == 2)
            {
                avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("sticker_skin_selected") == 3)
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
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 1.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 2.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 3.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("sticker_skin_selected") == 1)
        {
            avatars_locked1.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked1.transform.GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked1.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("sticker_skin_selected") == 2)
        {
            avatars_locked2.transform.GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked2.transform.GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked2.transform.GetChild(4).transform.gameObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("sticker_skin_selected") == 3)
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