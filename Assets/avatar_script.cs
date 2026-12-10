using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class avatar_script : MonoBehaviour
{
    public GameObject avatars_default, avatars_locked, purchasing_avatars, less_coin_panel;
    public GameObject avatarz, avatarz2;
    private int lock_int = 0;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
        // PlayerPrefs.SetInt("Coins", 1000);
        if (!PlayerPrefs.HasKey("avatar_man_selected"))
        {
            PlayerPrefs.SetInt("avatar_man_selected", 0);
        }
        //Invoke("latecallz", 4);
    }
    public void latecallz()
    {
        for (int i = 0; i <= 5; i++)//LOCKED AVATAR
        {
            if (PlayerPrefs.GetInt("Unlocked_avatar_man" + i.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }
        for (int i = 0; i <= 5; i++)// purchasingavatar
        {
            if (PlayerPrefs.GetInt("purchased_avatar_man" + i.ToString()) == 1)
            {
                purchasing_avatars.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }
        tickavtar_update_START();
        ChangeSprite();
       // Invoke("check_changed_firbase_off", 4);
    }
    public void latecallz_current()
    {
        for (int i = 0; i <= 5; i++)//LOCKED AVATAR
        {
            if (PlayerPrefs.GetInt("Unlocked_avatar_man" + i.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }
        for (int i = 0; i <= 5; i++)// purchasingavatar
        {
            if (PlayerPrefs.GetInt("purchased_avatar_man" + i.ToString()) == 1)
            {
                purchasing_avatars.transform.GetChild(i).GetChild(1).transform.gameObject.SetActive(false);
            }
        }
        tickavtar_update();
        ChangeSprite();
        // Invoke("check_changed_firbase_off", 4);
    }
    void check_changed_firbase_off(){
        //PlayerPrefs.SetInt("check_changed_firbase", 0);        
        }
    void tickavtar_update_START()
    {
        for (int aa = 0; aa <= 17; aa++)
        {
            if (aa >= 6 && aa <= 11) //locked
            {
                lock_int = aa - 6;
                if (PlayerPrefs.GetInt("Unlocked_avatar_man" + lock_int.ToString()) == 1)
                {
                    avatars_locked.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 1.0f);
                    avatars_locked.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(false);//locked
                }
                else
                {
                    avatars_locked.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 0.4f);
                    avatars_locked.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(true);//locked
                }
            }
            else if (aa >= 12 && aa <= 17) //purchaser
            {
                lock_int = aa - 12;
                if (PlayerPrefs.GetInt("purchased_avatar_man" + lock_int.ToString()) == 1)
                {
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(true);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(true);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(false);//locked
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 1.0f);
                }
                else
                {
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(true);//locked
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 0.4f);
                }
            }
            else if (aa <= 5) //default
            {
                avatars_default.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
            }
        }
        if (PlayerPrefs.GetInt("avatar_man_selected") <= 5) //default
        {
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(3).transform.gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("avatar_man_selected") >= 6 && PlayerPrefs.GetInt("avatar_man_selected") <= 11)//locked
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 6).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 6).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 6).GetChild(3).transform.gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("avatar_man_selected") >= 12 && PlayerPrefs.GetInt("avatar_man_selected") <= 17)//purchased
        {
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 12).GetChild(1).transform.gameObject.SetActive(false);
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 12).GetChild(2).transform.gameObject.SetActive(false);
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 12).GetChild(3).transform.gameObject.SetActive(true);
        }
      
    }
    void tickavtar_update()
    {       
        for (int aa = 0; aa <= 17; aa++)
        {
            if (aa >= 6 && aa <= 11) //locked
            {
                lock_int = aa-6;
                if (PlayerPrefs.GetInt("Unlocked_avatar_man" + lock_int.ToString())== 1)
                {
                    avatars_locked.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255,1.0f);
                    avatars_locked.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(true);
                    avatars_locked.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(false);//locked
                }
                else
                {
                    avatars_locked.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 0.4f);
                    avatars_locked.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    avatars_locked.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(true);//locked
                }              
            }
           else if (aa >= 12 && aa <= 17) //purchaser
            {
                lock_int = aa -12;
                if (PlayerPrefs.GetInt("purchased_avatar_man" + lock_int.ToString()) == 1)
                {
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(true);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(true);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(false);//locked
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 1.0f);
                }
                else
                {
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(1).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(2).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(3).transform.gameObject.SetActive(false);
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(4).transform.gameObject.SetActive(true);//locked
                    purchasing_avatars.transform.GetChild(lock_int).GetChild(0).transform.gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 0.4f);
                }              
            }
            else if (aa <= 5 ) //default
            {              
                avatars_default.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
            }
        }
        if (PlayerPrefs.GetInt("avatar_man_selected") <= 5) //default
        {
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(3).transform.gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("avatar_man_selected") >= 6 && PlayerPrefs.GetInt("avatar_man_selected") <= 11)//locked
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")- 6).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 6).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 6).GetChild(3).transform.gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("avatar_man_selected") >= 12 && PlayerPrefs.GetInt("avatar_man_selected") <= 17)//purchased
        {
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")-12).GetChild(1).transform.gameObject.SetActive(false);
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 12).GetChild(2).transform.gameObject.SetActive(false);
            purchasing_avatars.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected") - 12).GetChild(3).transform.gameObject.SetActive(true);
        }
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetInt("avatar_man_selected", aa);
        tickavtar_update();
        ChangeSprite();
    }
    public void ChangeSprite()
    {
        for (int aa = 0; aa <= 17; aa++)
        {
            if (aa == PlayerPrefs.GetInt("avatar_man_selected"))
            {
                avatarz.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
                avatarz2.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
            }
            else
            {
                avatarz.transform.GetChild(aa).transform.gameObject.SetActive(false);
                avatarz2.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
        }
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
        if(lockd == 0 && PlayerPrefs.GetInt("Coins") >= 120)
        {
          
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "120".ToString();                
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("avatar_man_selected", 6);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 120);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else if (lockd == 1 && PlayerPrefs.GetInt("Coins") >= 150)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "150".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("avatar_man_selected", 7);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 150);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else if (lockd ==2 && PlayerPrefs.GetInt("Coins") >= 170)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "170".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("avatar_man_selected", 8);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 170);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("Coins") >= 170)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "170".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("avatar_man_selected", 9);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 170);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else if (lockd == 4 && PlayerPrefs.GetInt("Coins") >= 200)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "200".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("avatar_man_selected", 10);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 200);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else if (lockd == 5 && PlayerPrefs.GetInt("Coins") >= 250)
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
                PlayerPrefs.SetInt("avatar_man_selected", 11);
                PlayerPrefs.SetInt("Unlocked_avatar_man" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 250);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                tickavtar_update();
                ChangeSprite();
            }
        }
        else
        {
            less_coin_panel.SetActive(true);
        }
    }
    public void avatr_puchaser(int purchaserz)
    {
        
        if (purchaserz == 0)
        {
            Purchaser._instance.BuyVIP_avatar_1();
        }
        else if (purchaserz == 1)
        {
            Purchaser._instance.BuyVIP_avatar_2();
        }
        else if (purchaserz == 2)
        {
            Purchaser._instance.BuyVIP_avatar_3();
        }
        else if (purchaserz == 3)
        {
            Purchaser._instance.BuyVIP_avatar_4();
        }
        else if (purchaserz == 4)
        {
            Purchaser._instance.BuyVIP_avatar_5();
        }
        else if (purchaserz == 5)
        {
            Purchaser._instance.BuyVIP_avatar_6();
        }
    }
    public void less_coin_panel_close()
    {
        less_coin_panel.SetActive(false);       
    }
    public void avatr_purchased(string buyavtz)
    {
        //PlayerPrefs.SetInt("avatar_man_selected", aa);
    }
   
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime==true)
        {
            if (PlayerPrefs.GetString("checked") == "done")
            {
                PlayerPrefs.SetString("checked", "no");
                PlayerPrefs.SetInt("avatar_man_selected", PlayerPrefs.GetInt("avatar_man_selected_login")); 
                latecallz();
            }
            else
            {
                latecallz();
            }              
          
            firsttime = false;
            
        }
        if (PlayerPrefs.GetString("avatar_purchased") == "done")
        {
            PlayerPrefs.SetString("avatar_purchased", "no");
            Invoke("latecallz_current", 0.2f);
        }
    }
}