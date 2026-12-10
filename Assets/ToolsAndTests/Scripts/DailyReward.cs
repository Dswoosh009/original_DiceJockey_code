using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DailyReward : MonoBehaviour
{
    public static DailyReward Instance;
    [SerializeField]
    private Button[] _dailyRewardBtns;

    [SerializeField]
    private RewardData _rewardData;
    [SerializeField]
    private TextMeshProUGUI _congratsMsg_tmp;

    [SerializeField]
    private GameObject DailyRewardPanel;
    [SerializeField]
    ///private Text _coinsText;
    private bool ShowReward()
    {
       
        string lastDateData = PlayerPrefs.GetString("LastDate");
        DateTime lastDate = DateTime.ParseExact(lastDateData, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime currdat = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
       // print("Show rewardddddddddddddddddddddddddddddddddddddddddddddddddddd 2222222222222222222222222");
        if (currdat >= lastDate.AddDays(1))
            return true;
        else
            return false;
    }
    private void Update()
    {
        // print("lastdayyyyyyyyyyyyyyyyyyyyyyyyyyyyy " + PlayerPrefs.GetString("LastDate"));
        // print("daycountttttttttttttttttttttttttttt " + PlayerPrefs.GetInt("daycount"));
        //  print("rewardclaimeddddddddddddddddddddddd " + PlayerPrefs.GetInt("RewardClaimed"));
        //   print(PlayerPrefs.GetInt("Daily_rewardcoll") + "Daily_rewardcoll"));
        //  print(ShowReward() + "showrewarddddddddddddddddddddddddddddd");
         // print(_rewardData.GetDay(dayNum + 1).Coins + "showrewarddddddddddddddddddddddddddddd");
       

    }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {        
    }
    public IEnumerator InitializeDailyReward()
    {
        yield return new WaitForSeconds(2f);
        int dayNum = PlayerPrefs.GetInt("daycount");
        _congratsMsg_tmp.text = "Congratulations! You Got A Daily Reward Of " + _rewardData.GetDay(dayNum+1).Coins + " Coins";
        Debug.Log("Reward Claimed haris = " + PlayerPrefs.GetInt("RewardClaimed"));
        if (PlayerPrefs.GetInt("RewardClaimed") != 1 || ShowReward())
        {
            PlayerPrefs.SetInt("which_mini_game_play", UnityEngine.Random.Range(1, 3));
            GetDailyRewards();
             // print("Show rewardddddddddddddddddddddddddddddddddddddddddddddddddddd haris " + PlayerPrefs.GetInt("which_mini_game_play"));
            // DailyRewardPanel.SetActive(true); ///HARIS
        }
        //Debug.Log(dayNum+"daynummmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm");
       // print(dayNum + "daynummmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm");
    }
    public void OnClickClaimReward()
    {
        GetDailyRewards();        
        DailyRewardPanel.SetActive(false);
    }
    public void GetDailyRewards()
    {
        int dayNum = PlayerPrefs.GetInt("daycount");
        PlayerPrefs.SetInt("Daily_rewardcoll", dayNum);        
        //_dailyRewardBtns[PlayerPrefs.GetInt("daycount") - 1].interactable = false;
        PlayerPrefs.SetString("LastDate", DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
       // _congratsMsg_tmp.text = "Congratulations! You Got A Daily Reward Of " + _rewardData.GetDay(dayNum + 1).Coins + " Coins";
        _congratsMsg_tmp.text = "Congratulations! You Got A Daily Reward Of " + _rewardData.GetDay(dayNum + 1).Coins + "Kiosk";
        // PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + _rewardData.GetDay(dayNum + 1).Coins);
       // PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + _rewardData.GetDay(dayNum + 1).Coins);        
        PlayerPrefs.SetInt("daycount", dayNum + 1);
        //DataCollector.instance.SetValues();
       // DataCollector.instance.SetValues_for_rewards();
        DataCollector.instance.setCoins();
        DataCollector.instance.SetValues();
        //_coinsText.text = PlayerPrefs.GetInt("Coins").ToString();
    }
}