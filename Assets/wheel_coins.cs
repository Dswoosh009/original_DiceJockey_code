using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class wheel_coins : MonoBehaviour
{
    private int die1, die2, total_count;
    private float dice_reward;
    public Text total_roll_num,formula_num;
    public GameObject one_time_over_panel, roll_dice_panel, playbtn, free_dice_panel, rewarded_panel, buy_panel, DAILY_Reward;
    public GameObject wheel_off1, wheel_off2, wheel_off3, wheel_off4;

    public GameObject g1, g2, g3, g4;
    // Start is called before the first frame update
    void Start()
    {
        playbtn.GetComponent<Button>().interactable = true;
        free_dice_panel.SetActive(true);
        PlayerPrefs.SetString("run_wheelZ", "done");
        PlayerPrefs.SetString("run_wheel", "done");
        PlayerPrefs.SetFloat("_wheel_factor_coins", 1.1f);
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);    
    }
    public void free_dice_panel_fun()
    {
        free_dice_panel.SetActive(true);
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);
    }
    public void rewarded_panel_fun()
    {
        rewarded_panel.SetActive(true);
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);
    }
    public void buy_panel_fun()
    {
        buy_panel.SetActive(true);
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);
    }
    public void buy_panel_fun_closed()
    {
        buy_panel.SetActive(false);
        wheel_off1.SetActive(true);
        wheel_off2.SetActive(true);
        wheel_off3.SetActive(true);
        wheel_off4.SetActive(true);
    }
    public void rewarded_panel_fun_closed()
    {
        rewarded_panel.SetActive(false);
        buy_panel.SetActive(false);
        wheel_off1.SetActive(true);
        wheel_off2.SetActive(true);
        wheel_off3.SetActive(true);
        wheel_off4.SetActive(true);
    }
    public void free_dice_panel_fun_closed()
    {
        wheel_off1.SetActive(true);
        wheel_off2.SetActive(true);
        wheel_off3.SetActive(true);
        wheel_off4.SetActive(true);
        free_dice_panel.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetString("wheel_roll_once_purchased") == "done")
        {
            playbtn.GetComponent<Button>().interactable = true;
            playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "PLAY NOW".ToString();
            PlayerPrefs.SetFloat("_wheel_factor_coins", 4.1f);
            PlayerPrefs.SetString("run_wheel", "done");
            PlayerPrefs.SetString("wheel_roll_once_purchased", "no");
            buy_panel.SetActive(false);
            rewarded_panel.SetActive(false);
            wheel_off1.SetActive(true);
            wheel_off2.SetActive(true);
            wheel_off3.SetActive(true);
            wheel_off4.SetActive(true);
        }
        if (PlayerPrefs.GetString("run_wheelZ") == "no")
        {
            playdice_roll();
            PlayerPrefs.SetString("run_wheelZ", "done");
        }
        if (PlayerPrefs.GetString("reward_claimed")== "done"){
            total_count_fun();
            PlayerPrefs.SetString("reward_claimed", "no");
        }
    }
    public void playdice_roll()
    {
        if (PlayerPrefs.GetString("run_wheel") == "done")
        {
            PlayerPrefs.SetString("run_wheel", "no");
            playbtn.GetComponent<Button>().interactable = false;           
         
           // Invoke("total_count_fun", 5.1f);          
        }
        else
        {
            playbtn.GetComponent<Button>().interactable = false;
            PlayerPrefs.SetFloat("_wheel_factor_coins", 1.1f);
            one_time_over();
        }
       
    }
    void total_count_fun()
    {
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);
        playbtn.GetComponent<Button>().interactable = true;
        rewarded_panel.SetActive(true);
        formula_num.text = "(SPIN WHEEL REWARD)x" + PlayerPrefs.GetFloat("_wheel_factor_coins").ToString();
        dice_reward = Mathf.Round(PlayerPrefs.GetInt("Coins_added") * PlayerPrefs.GetFloat("_wheel_factor_coins"));
        total_roll_num.text = "(" + PlayerPrefs.GetInt("Coins_added") + ")x" + PlayerPrefs.GetFloat("_wheel_factor_coins") + " = " + dice_reward.ToString();
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
    }

   
    void one_time_over()
    {
        wheel_off1.SetActive(false);
        wheel_off2.SetActive(false);
        wheel_off3.SetActive(false);
        wheel_off4.SetActive(false);
        playbtn.GetComponent<Button>().interactable = true;
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
        buy_panel.SetActive(true);
    }
    public void buyfactor_multiplier()
    {
        Purchaser._instance.buy_run_wheel_mini();
    }
    public void close_onetime_panel()
    {
        rewarded_panel.SetActive(false);
        buy_panel.SetActive(false);
        free_dice_panel.SetActive(false);
        wheel_off1.SetActive(true);
        wheel_off2.SetActive(true);
        wheel_off3.SetActive(true);
        wheel_off4.SetActive(true);
    }
    public void claimed_panel()
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + PlayerPrefs.GetInt("Coins_added"));
        PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + PlayerPrefs.GetInt("Coins_added"));
        DataCollector.instance.setCoins();
        playbtn.GetComponent<Button>().interactable = true;
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
        playbtn.GetComponent<Button>().interactable = true;
        rewarded_panel.SetActive(false);
        wheel_off1.SetActive(true);
        wheel_off2.SetActive(true);
        wheel_off3.SetActive(true);
        wheel_off4.SetActive(true);
        DAILY_Reward.transform.GetComponent<DailyReward>().GetDailyRewards();        
    }   
    public void cloSe_roll_dice_panel()
    {
        if (rewarded_panel.activeSelf)
        {
            playbtn.GetComponent<Button>().interactable = true;
            playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
            playbtn.GetComponent<Button>().interactable = true;
            rewarded_panel.SetActive(false);
            wheel_off1.SetActive(true);
            wheel_off2.SetActive(true);
            wheel_off3.SetActive(true);
            wheel_off4.SetActive(true);
        }
        else if (buy_panel.activeSelf)
        {
            wheel_off1.SetActive(true);
            wheel_off2.SetActive(true);
            wheel_off3.SetActive(true);
            wheel_off4.SetActive(true);
            playbtn.GetComponent<Button>().interactable = true;
            // playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
            buy_panel.SetActive(false);
        }
        else
        {
            playbtn.GetComponent<Button>().interactable = true;
            free_dice_panel.SetActive(true);
            roll_dice_panel.SetActive(false);
            wheel_off1.SetActive(false);
            wheel_off2.SetActive(false);
            wheel_off3.SetActive(false);
            wheel_off4.SetActive(false);

            g1.GetComponent<Camera>().enabled = true;
            g2.GetComponent<Camera>().enabled = true;
            g2.transform.GetChild(0).gameObject.SetActive(true);
            g3.GetComponent<Canvas>().enabled = true;
            g4.SetActive(true);
        }
    }
}