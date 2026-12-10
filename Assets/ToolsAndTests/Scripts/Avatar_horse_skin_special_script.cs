using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Avatar_horse_skin_special_script : MonoBehaviour
{
   
    public GameObject avatars_locked,horses, less_coin_panel;
    // Start is called before the first frame update
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;

        if (!PlayerPrefs.HasKey("Selectedhorsedisplay_special"))
        {
            PlayerPrefs.SetInt("Selectedhorsedisplay_special", 12);       
            PlayerPrefs.SetInt("Unlocked_Horses_special" + 0.ToString(), 0);
           // avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(false);
        }
       // Invoke("latecallz", 5);
    }
   public void latecallz()
    {
        for (int i = 0; i <= 5; i++)//LOCKED AVATAR
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses_special" + i.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }           
        Invoke("horse_skin_update_start", 1.5f);
        Invoke("getrighthorse", 1);
    }
    void getrighthorse()
    {
        horses.transform.GetComponent<horse_dispalyed_among_3>().special_horse_dispalyed_update();
    }
    public void horse_skin_update()
    {
        for (int aa = 0; aa <= 5; aa++)
        {           
                if (PlayerPrefs.GetInt("Unlocked_Horses_special" + aa.ToString()) == 1)
                {
                    avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(false);//locked
                }
                else
                {
                    if (aa != 0)
                    {
                        avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(false);
                        avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(false);
                        avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                        avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(true);//locked
                    }
                    else
                    {
                        avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(true);
                        avatars_locked.transform.GetChild(0).GetChild(2).transform.gameObject.SetActive(true);
                        avatars_locked.transform.GetChild(0).GetChild(3).transform.gameObject.SetActive(false);
                        avatars_locked.transform.GetChild(0).GetChild(4).transform.gameObject.SetActive(false);                   
                    }                   
                }                     
        }
        if (PlayerPrefs.GetInt("Selectedhorse") >= 12)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") -12).GetChild(1).transform.gameObject.SetActive(false);

            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") -12).GetChild(2).transform.gameObject.SetActive(false);

            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") -12).GetChild(3).transform.gameObject.SetActive(true);
        }
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    public void horse_skin_update_achievements()
    {
        for (int aa = 0; aa <= 5; aa++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses_special" + aa.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(false);//locked
            }
            else
            {
                if (aa != 0)
                {
                    avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(true);//locked
                }
                else
                {
                    avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(0).GetChild(2).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(0).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(0).GetChild(4).transform.gameObject.SetActive(false);
                }
            }
        }       
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    
    void horse_skin_update_start()
    {
        for (int aa = 0; aa <= 5; aa++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses_special" + aa.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(false);//locked
            }
            else
            {
                if (aa != 0)
                {
                    avatars_locked.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(aa).GetChild(4).transform.gameObject.SetActive(true);//locked
                }
                else
                {
                    avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(0).GetChild(2).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(0).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(0).GetChild(4).transform.gameObject.SetActive(false);
                }
            }
        }
        if (PlayerPrefs.GetInt("Selectedhorse") >= 12)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") - 12).GetChild(1).transform.gameObject.SetActive(false);

            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") - 12).GetChild(2).transform.gameObject.SetActive(false);

            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse") - 12).GetChild(3).transform.gameObject.SetActive(true);
        }      
    }
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetInt("Selectedhorse", aa);
        horse_skin_update();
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
    public void avatr_locked(int lockd)
    {      
        if (lockd == 0 && PlayerPrefs.GetInt("kiosk") >= 1000)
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
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 1000);
                PlayerPrefs.SetInt("Selectedhorse", 12);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        }
        else if (lockd == 1 && PlayerPrefs.GetInt("kiosk") >= 1500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "1500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", 13);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 1500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        }
        else if (lockd == 2 && PlayerPrefs.GetInt("kiosk") >= 2000)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "2000".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", 14);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 2000);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("kiosk") >= 2500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "2500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", 15);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 2500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        }
        else if (lockd == 4 && PlayerPrefs.GetInt("kiosk") >= 3000)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "3000".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", 16);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 3000);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        }
        else if (lockd == 5 && PlayerPrefs.GetInt("kiosk") >= 3500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "3500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", 17);
                PlayerPrefs.SetInt("Unlocked_Horses_special" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") - 3500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                PlayerPrefs.SetInt("achievements" + 23, 1);//achievement 24
                horse_skin_update();
            }
        } 
        else
        {
            less_coin_panel.SetActive(true);
        }
    }  
    public void less_coin_panel_close()
    {
        less_coin_panel.SetActive(false);
       
    } 
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            latecallz();
        }

    }
}
