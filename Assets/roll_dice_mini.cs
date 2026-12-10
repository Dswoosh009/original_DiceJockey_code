using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class roll_dice_mini : MonoBehaviour
{
    private int die1, die2,total_count;
    private float dice_reward;
    public Text total_roll_num, formula_num;
    public GameObject one_time_over_panel, roll_dice_panel,playbtn,free_dice_panel, rewarded_panel, buy_panel,DAILY_Reward;
    // Start is called before the first frame update
    void Start()
    {
        playbtn.GetComponent<Button>().interactable = true;
        free_dice_panel.SetActive(true);
        PlayerPrefs.SetString("run_dice", "done");
        PlayerPrefs.SetFloat("_roll_factor_coins", 1.1f);
      //  playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "PLAY".ToString();
    }
    public void free_dice_panel_fun()
    {
        free_dice_panel.SetActive(true);
    }
    public void rewarded_panel_fun()
    {
        rewarded_panel.SetActive(true);
    }
    public void buy_panel_fun()
    {
        buy_panel.SetActive(true);
    }
    public void buy_panel_fun_closed()
    {
        buy_panel.SetActive(false);
    }
    public void rewarded_panel_fun_closed()
    {
        rewarded_panel.SetActive(false);
        buy_panel.SetActive(false);
    }
    public void free_dice_panel_fun_closed()
    {
        free_dice_panel.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetString("dice_roll_once_purchased")== "done"){
            playbtn.GetComponent<Button>().interactable = true;
            playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "PLAY NOW".ToString();
            PlayerPrefs.SetFloat("_roll_factor_coins", 4.1f);
            PlayerPrefs.SetString("run_dice", "done");
            PlayerPrefs.SetString("dice_roll_once_purchased", "no");
            buy_panel.SetActive(false);
            rewarded_panel.SetActive(false);
        }
      
    }
    public void playdice_roll()
    {  if (PlayerPrefs.GetString("run_dice") == "done")
        {
            PlayerPrefs.SetString("run_dice", "no");
            playbtn.GetComponent<Button>().interactable = false;
              die1 = Random.Range(1, 7);
            die2 = Random.Range(1, 7);
            total_count = die1 + die2;
            if (total_count == 12)
            {
                PlayerPrefs.SetInt("achievements" + 16, 0);//ACHIEVEMENT 17
            }
            dice_reward = Mathf.Round(2 * total_count * PlayerPrefs.GetFloat("_roll_factor_coins"));
            Invoke("total_count_fun", 4.5f);
            DiceTweener.Instance.AnimateDices3D(die1, die2);     
        }
        else
        {
            playbtn.GetComponent<Button>().interactable = false;
            PlayerPrefs.SetFloat("_roll_factor_coins", 1.1f);
            one_time_over();
        }
    }
    void total_count_fun()
    {
        playbtn.GetComponent<Button>().interactable = true;
        rewarded_panel.SetActive(true);
        formula_num.text = "(2xDICE REWARD)x" + PlayerPrefs.GetFloat("_roll_factor_coins").ToString();
        total_roll_num.text = "(2x" + total_count + ")x" + PlayerPrefs.GetFloat("_roll_factor_coins") + " = " + dice_reward.ToString();
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
    }
    void one_time_over()
    {
        playbtn.GetComponent<Button>().interactable = true;
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
        buy_panel.SetActive(true);
    }
    public void buyfactor_multiplier()
    {
        Purchaser._instance.buy_roll_dice_mini();
    }
    public void close_onetime_panel()
    {
        rewarded_panel.SetActive(false);
        buy_panel.SetActive(false);
        free_dice_panel.SetActive(false);
    }
    public void claimed_reward()
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") +Mathf.RoundToInt( dice_reward));       
        PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") +Mathf.RoundToInt(dice_reward));
        DataCollector.instance.setCoins();
        playbtn.GetComponent<Button>().interactable = true;
        playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
        playbtn.GetComponent<Button>().interactable = true;
        rewarded_panel.SetActive(false);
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
        }
       else if (buy_panel.activeSelf)
        {
            playbtn.GetComponent<Button>().interactable = true;
           // playbtn.transform.GetChild(0).GetComponent<TMP_Text>().text = "BUY".ToString();
            buy_panel.SetActive(false);
        }
        else
        {
            playbtn.GetComponent<Button>().interactable = true;
            free_dice_panel.SetActive(true);
            roll_dice_panel.SetActive(false);
        } 
    }
}