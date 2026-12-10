using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Avatar_horse_skin_script : MonoBehaviour
{
   
    public GameObject avatars_locked,horses, less_coin_panel;
    // Start is called before the first frame update
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;

        if (!PlayerPrefs.HasKey("Selectedhorse"))
        {
            PlayerPrefs.SetInt("Selectedhorse", 0);       
            PlayerPrefs.SetInt("Unlocked_Horses" + 0.ToString(), 1);
            avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(false);
        }
        //Invoke("latecallz", 5);
    }
   public void latecallz()
    {
        for (int i = 0; i <= 11; i++)//LOCKED AVATAR
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses" + i.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }       
        Invoke("horse_skin_update_start", 1);
        Invoke("getrighthorse", 1);
    }
    void getrighthorse()
    {
        horses.transform.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
    }
    public void horse_skin_update()
    {
        for (int aa = 0; aa <= 11; aa++)
        {           
                if (PlayerPrefs.GetInt("Unlocked_Horses" + aa.ToString()) == 1)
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
       // print("SELECTEDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD " + PlayerPrefs.GetInt("Selectedhorse"));
        if (PlayerPrefs.GetInt("Selectedhorse") == 0)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(4).transform.gameObject.SetActive(false);
        }
        else
        {
            if (PlayerPrefs.GetInt("Selectedhorse") <= 11)
            {
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(4).transform.gameObject.SetActive(false);
            }
        }
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar1.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) + "/4".ToString();
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    public void horse_skin_update_for_achievement()
    {
        for (int aa = 0; aa <= 11; aa++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses" + aa.ToString()) == 1)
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
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar1.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) + "/4".ToString();
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    void horse_skin_update_start()
    {
        for (int aa = 0; aa <= 11; aa++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Horses" + aa.ToString()) == 1)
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
        if (PlayerPrefs.GetInt("Selectedhorse") == 0)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(4).transform.gameObject.SetActive(false);
        }
        else
        {
            if (PlayerPrefs.GetInt("Selectedhorse") <= 11)
            {
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(3).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedhorse")).GetChild(4).transform.gameObject.SetActive(false);
            }
        }
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar1.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) + "/4".ToString();      
    }
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetInt("Selectedhorse", aa);
        horse_skin_update();
    }


    public GameObject plus_permission, Filled_bar, Filled_bar1;
    public bool granted_perm = false;
    public TMP_Text selling_price_perm;
    //  public int TESTT = 0;
    public void plus_horse()
    {

        PlayerPrefs.SetInt("pluscount_horse", PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")));
        if (PlayerPrefs.GetInt("pluscount_horse") <= 2)
        {
            if (PlayerPrefs.GetInt("Coins") >= 100)
            {
                if (granted_perm == false)
                {
                    plus_permission.SetActive(true);
                    selling_price_perm.text = "100".ToString();
                }
                else
                {
                    plus_permission.SetActive(false);
                    granted_perm = false;
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 100);
                    PlayerPrefs.SetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("pluscount_horse") + 1);
                    Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
                    Filled_bar1.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) / 4f;
                    Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) + 1) + "/4".ToString();
                    if(PlayerPrefs.GetInt("plus_horse" + PlayerPrefs.GetInt("Selectedhorse")) == 3){
                        PlayerPrefs.SetInt("achievements" + 21, 1);//achievement 22
                    }
                    DataCollector.instance.SetValues();
                    DataCollector.instance.setCoins();
                }
            }
            else
            {
                less_coin_panel.SetActive(true);
            }
        }
    }
    public void accepted_perm()
    {
        granted_perm = true;
        plus_permission.SetActive(false);
        plus_horse();
    }
    public void accepted_not_perm()
    {
        granted_perm = false;
        plus_permission.SetActive(false);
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
        //PlayerPrefs.SetInt("Coins", 1000);
        if (lockd == 0 )
        {
            PlayerPrefs.SetInt("Selectedhorse", 0);
            PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
            avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
            horse_skin_update(); 
        }
        else if (lockd == 1 && PlayerPrefs.GetInt("Coins") >= 550)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "550".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 550);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 2 && PlayerPrefs.GetInt("Coins") >= 600)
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
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 600);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("Coins") >= 650)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "650".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 650);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 4 && PlayerPrefs.GetInt("Coins") >= 700)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "700".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 700);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 5 && PlayerPrefs.GetInt("Coins") >= 750)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "750".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 750);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 6 && PlayerPrefs.GetInt("Coins") >= 800)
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
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 800);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 7 && PlayerPrefs.GetInt("Coins") >= 850)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "850".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 850);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 8 && PlayerPrefs.GetInt("Coins") >= 900)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "900".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 900);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 9 && PlayerPrefs.GetInt("Coins") >= 950)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "950".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 950);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 10 && PlayerPrefs.GetInt("Coins") >= 1000)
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
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 1000);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 11 && PlayerPrefs.GetInt("Coins") >= 1100)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "1100".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedhorse", lockd);
                PlayerPrefs.SetInt("Unlocked_Horses" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 1100);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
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
