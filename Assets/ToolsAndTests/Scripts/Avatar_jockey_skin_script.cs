using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Avatar_jockey_skin_script : MonoBehaviour
{
    public GameObject avatars_locked, less_coin_panel, horses;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
        // PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("Unlocked_Jockey" + 0.ToString(), 1);
        if (!PlayerPrefs.HasKey("Selectedjockey"))
        {
            PlayerPrefs.SetInt("Selectedjockey", 0);
            PlayerPrefs.SetInt("Unlocked_Jockey" + 0.ToString(), 1);          
            avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(false);
        }
       // Invoke("horse_skin_update_start", 5.5f);
    } 

    public int dress_counter = 0;
    public GameObject nextbtn, next_btn_interactact, backbtn, back_btn_interactact;
    public void dress_nxt()
    {
        if (dress_counter <= PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey"))-1)
        {
            backbtn.GetComponent<Button>().interactable = true;
            back_btn_interactact.GetComponent<Button>().interactable = true;
            nextbtn.GetComponent<Button>().interactable = true;
            next_btn_interactact.GetComponent<Button>().interactable = true;
            dress_counter++;
        }
        else
        {
            nextbtn.GetComponent<Button>().interactable = false;
            next_btn_interactact.GetComponent<Button>().interactable = false;           
        }
        PlayerPrefs.SetInt("dress_counter_check", dress_counter);
        horses.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"));     
        
            if (dress_counter == PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")))
            {
                nextbtn.GetComponent<Button>().interactable = false;
                next_btn_interactact.GetComponent<Button>().interactable = false;
                backbtn.GetComponent<Button>().interactable = true;
                back_btn_interactact.GetComponent<Button>().interactable = true;
            }
       
    }


    public void dress_bck()
    {

        if (dress_counter > 0)
        {
            nextbtn.GetComponent<Button>().interactable = true;
            next_btn_interactact.GetComponent<Button>().interactable = true;
            backbtn.GetComponent<Button>().interactable = true;
            back_btn_interactact.GetComponent<Button>().interactable = true;
            dress_counter--;
        }
        else
        {
            backbtn.GetComponent<Button>().interactable = false;
            back_btn_interactact.GetComponent<Button>().interactable = false;
            // dress_counter = 3;
        }       
        PlayerPrefs.SetInt("dress_counter_check", dress_counter);
        horses.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"));
        if (dress_counter == 0)
        {
            backbtn.GetComponent<Button>().interactable = false;
            back_btn_interactact.GetComponent<Button>().interactable = false;
            nextbtn.GetComponent<Button>().interactable = true;
            next_btn_interactact.GetComponent<Button>().interactable = true;
        }
    }


    public GameObject plus_permission,Filled_bar;
    public bool granted_perm = false;
    public TMP_Text selling_price_perm;
  //  public int TESTT = 0;
    public void plus_jockey()
    {
  
        PlayerPrefs.SetInt("pluscount", PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")));
        if (PlayerPrefs.GetInt("pluscount") <= 2)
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
                    PlayerPrefs.SetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey"), PlayerPrefs.GetInt("pluscount") + 1);
                    Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) / 4f;
                    Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) + "/4".ToString();
                    if(PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey"))==3)
                    {
                        PlayerPrefs.SetInt("achievements" + 22, 1);//achievement 23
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
        plus_jockey();
    }
    public void accepted_not_perm()
    {
        granted_perm = false;
        plus_permission.SetActive(false);
    }

    public void avatr_open(int aa)
    {
        if (aa == 0)
        {
            PlayerPrefs.SetInt("Selectedjockey", 0);
            PlayerPrefs.SetInt("Unlocked_Jockey" + 0.ToString(), 1);
        }
        PlayerPrefs.SetInt("Selectedjockey", aa);      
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
       
        if (lockd == 0)
        {
            PlayerPrefs.SetInt("Selectedjockey", 0);
            PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
            avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
            horse_skin_update();
        }
        else if (lockd == 1 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 2 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 3 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 4 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 5 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 6 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 7 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 8 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }
        else if (lockd == 9 && PlayerPrefs.GetInt("Coins") >= 500)
        {
            if (granted == false)
            {
                PlayerPrefs.SetInt("clicked_locked_btn", lockd);
                permission_panel.SetActive(true);
                selling_price.text = "500".ToString();
            }
            else
            {
                granted = false;
                PlayerPrefs.SetInt("Selectedjockey", lockd);
                PlayerPrefs.SetInt("Unlocked_Jockey" + lockd.ToString(), 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - 500);
                avatars_locked.transform.GetChild(lockd).GetChild(4).transform.gameObject.SetActive(false);
                horse_skin_update();
            }
        }   
        else
        {
            less_coin_panel.SetActive(true);
        }
    }
    public void horse_skin_update()
    {
        for (int jj = 0; jj <= 9; jj++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Jockey" + jj.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(false);//locked
            }
            else
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(true);//locked                
            }
        }
        if (PlayerPrefs.GetInt("Selectedjockey") <= 9)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(4).transform.gameObject.SetActive(false);
        }
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) + "/4".ToString();
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    public void horse_skin_update_achievement()
    {
        for (int jj = 0; jj <= 9; jj++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Jockey" + jj.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(false);//locked
            }
            else
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(true);//locked                
            }
        }
      
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) + "/4".ToString();
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }   
    void horse_skin_update_start()
    {
        if (!PlayerPrefs.HasKey("Selectedjockey"))
        {
            PlayerPrefs.SetInt("Selectedjockey", 0);
            PlayerPrefs.SetInt("Unlocked_Jockey" + 0.ToString(), 1);
            avatars_locked.transform.GetChild(0).GetChild(1).transform.gameObject.SetActive(false);
        }
        for (int jj = 0; jj <= 9; jj++)
        {
            if (PlayerPrefs.GetInt("Unlocked_Jockey" + jj.ToString()) == 1)
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(true);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(false);//locked
            }
            else
            {
                avatars_locked.transform.GetChild(jj).GetChild(1).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(2).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(3).transform.gameObject.SetActive(false);
                avatars_locked.transform.GetChild(jj).GetChild(4).transform.gameObject.SetActive(true);//locked                
            }
        }
        if (PlayerPrefs.GetInt("Selectedjockey") <= 9)
        {
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(1).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(2).transform.gameObject.SetActive(false);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(3).transform.gameObject.SetActive(true);
            avatars_locked.transform.GetChild(PlayerPrefs.GetInt("Selectedjockey")).GetChild(4).transform.gameObject.SetActive(false);
        }
        Filled_bar.GetComponent<Image>().fillAmount = Mathf.Round(PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) / 4f;
        Filled_bar.transform.GetChild(0).GetComponent<TMP_Text>().text = (PlayerPrefs.GetInt("plus_jockey" + PlayerPrefs.GetInt("Selectedjockey")) + 1) + "/4".ToString();        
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
            horse_skin_update_start();
        }
    }
}
