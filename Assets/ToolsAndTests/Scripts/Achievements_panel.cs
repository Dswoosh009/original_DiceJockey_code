using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Achievements_panel : MonoBehaviour
{
    public GameObject content_go,main_menu,mysterybox,dialog_box_coin;
    public TMP_Text mysterybox_TEXT, dialog_box_coin_TEXT, dialog_box_coin_TITLE_TEXT;
    public GameObject avatar_script, horse_skin, horse_special_skin, jockeyskin, sticker_skin, tracks_skin, flag_manager;
    // Start is called before the first frame update
    void Start()
    {
        // Invoke("TESTTT", 5);
       // PlayerPrefs.SetInt("achievements" + 0, 1);
    }
    void TESTTT()
    {
        PlayerPrefs.SetInt("Selectedhorse", 0);
        PlayerPrefs.SetInt("Unlocked_Horses" + 1, 1);
        horse_skin.gameObject.GetComponent<Avatar_horse_skin_script>().horse_skin_update();
    }
    private void OnEnable()
    {
       
        if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
        {
            PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
        }
        if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
        {
            PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
        }
        if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
        {
            PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
        }

        achievements_updated();
    }
    public void Close_panel()
    {
        main_menu.SetActive(true);
        this.gameObject.SetActive(false);
    }
    public void claim_btn(int check_counter)
    {
        PlayerPrefs.SetInt("reward_panel" , check_counter);
        PlayerPrefs.SetInt("claim_btn" + check_counter, 1);  
        achievements_updated();
        achievement_reward_panel();
        reward_giving();
    }
    void reward_giving()
    {       
      if (PlayerPrefs.GetInt("achievements" + PlayerPrefs.GetInt("reward_panel")) == 1)
      {
            if (PlayerPrefs.GetInt("reward_panel") == 0)
            { 
                if (PlayerPrefs.GetInt("Unlocked_Horses" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 1);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 2);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 3);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 4);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 5);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 6);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 7);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 8);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 9);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 9, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 10) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 10);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 10, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 11) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 11);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 11, 1);
                }
                horse_skin.gameObject.GetComponent<Avatar_horse_skin_script>().horse_skin_update_for_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 1)
            {
                if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 0) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_tracks_skin" + 0, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_tracks_skin" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_tracks_skin" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_tracks_skin" + 2, 1);
                }
                tracks_skin.gameObject.GetComponent<Avatar_Tracks_skin_script>().horse_sticker_update();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 2)
            {
                if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 0) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 12);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 0, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 13);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 14);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 15);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 16);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 17);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 5, 1);
                }
                horse_special_skin.gameObject.GetComponent<Avatar_horse_skin_special_script>().horse_skin_update_achievements();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 4)
            {
                if (PlayerPrefs.GetInt("Unlocked_Jockey" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 1);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 2);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 3);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 4);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 5);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 6);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 7);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 8);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 9);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 9, 1);
                }
                jockeyskin.gameObject.GetComponent<Avatar_jockey_skin_script>().horse_skin_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 5)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 500);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 500);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 7)
            {
                if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 0) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 12);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 0, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 13);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 14);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 15);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 16);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 17);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 5, 1);
                }
                horse_special_skin.gameObject.GetComponent<Avatar_horse_skin_special_script>().horse_skin_update_achievements();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 8)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 1000);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 9)
            {
                if (PlayerPrefs.GetInt("Unlocked_Jockey" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 1);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 2);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 3);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 4);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 5);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 6);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 7);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 8);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 9);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 9, 1);
                }
                jockeyskin.gameObject.GetComponent<Avatar_jockey_skin_script>().horse_skin_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 10)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 5000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 5000);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 12)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 10000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 10000);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 13)
            {
                if (PlayerPrefs.GetInt("Unlocked_Horses" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 1);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 2);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 3);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 4);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 5);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 6);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 7);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 8);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 9);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 9, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 10) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 10);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 10, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses" + 11) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 11);
                    PlayerPrefs.SetInt("Unlocked_Horses" + 11, 1);
                }
                horse_skin.gameObject.GetComponent<Avatar_horse_skin_script>().horse_skin_update_for_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 14)
            {
                ///speed boost up
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 15)
            {
                if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_sticker_skin" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_sticker_skin" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_sticker_skin" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Unlocked_sticker_skin" + 3, 1);
                }               
                sticker_skin.gameObject.GetComponent<Avatar_sticker_skin_script>().horse_sticker_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 16)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 200);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 200);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 18)
            {
                if (PlayerPrefs.GetInt("Unlocked_Jockey" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 1);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 2);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 3);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 4);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 5);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 6);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 7);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 8);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 9);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 9, 1);
                }
                jockeyskin.gameObject.GetComponent<Avatar_jockey_skin_script>().horse_skin_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 19)
            {
                if (PlayerPrefs.GetInt("Unlocked_Jockey" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 1);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 2);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 3);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 4);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 5);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 6);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 7);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 8);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 9);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 9, 1);
                }
                jockeyskin.gameObject.GetComponent<Avatar_jockey_skin_script>().horse_skin_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 21)
            {
                if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 0) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 12);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 0, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 13);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 14);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 15);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 16);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Horses_special" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedhorse", 17);
                    PlayerPrefs.SetInt("Unlocked_Horses_special" + 5, 1);
                }
                horse_special_skin.gameObject.GetComponent<Avatar_horse_skin_special_script>().horse_skin_update_achievements();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 22)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 2000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 2000);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 24)
            {
                ///speed boost up
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 26)
            {
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 500);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 500);
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 27)
            {

                if (PlayerPrefs.GetInt("Unlocked_Jockey" + 1) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 1);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 1, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 2) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 2);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 2, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 3) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 3);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 3, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 4) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 4);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 4, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 5) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 5);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 5, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 6) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 6);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 6, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 7) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 7);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 7, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 8) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 8);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 8, 1);
                }
                else if (PlayerPrefs.GetInt("Unlocked_Jockey" + 9) == 0)
                {
                    PlayerPrefs.SetInt("Selectedjockey", 9);
                    PlayerPrefs.SetInt("Unlocked_Jockey" + 9, 1);
                }
                jockeyskin.gameObject.GetComponent<Avatar_jockey_skin_script>().horse_skin_update_achievement();
            }
            else if (PlayerPrefs.GetInt("reward_panel") == 28)
            {
                PlayerPrefs.SetInt("tropy_gold", PlayerPrefs.GetInt("tropy_gold") + 1);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 10000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 10000);             
            }
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        } 
    }
    void achievement_reward_panel()
    {
        if (PlayerPrefs.GetInt("reward_panel") == 0)
        {
            dialog_box_coin.SetActive(true);           
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "BEGINNER-LEVEL HORSE IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 1)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A NEW TRACK ENVIRONMENT IS GRANTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 2)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPECIAL HORSE SKIN IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 3)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "MYSTERY BOX".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 4)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A NEW JOCKEY IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 5)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 500 COINS IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 6)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "HIGH-VALUE MYSTERY BOX".ToString();
        }
      
        else if (PlayerPrefs.GetInt("reward_panel") == 7)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A PREMIUM HORSE SKIN IS GRANTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 8)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 1000 COINS IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 9)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPECIAL JOCKEY SKIN IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 10)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 5000 COINS IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 11)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "A RARE MYSTERY BOX".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 12)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 10000 COINS IS GRANTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 13)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A LEGENGARY HORSE SKIN IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 14)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPEED BOOST POWER - UP IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 15)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPECIAL BOARD STICKER IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 16)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 200 COINS IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 17)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "A RARE MYSTERY BOX".ToString();
        }
       
        else if (PlayerPrefs.GetInt("reward_panel") == 18)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPECIAL JOCKEY CARD IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 19)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BEGINNER-LEVEL JOCKEY IS GRANTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 20)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "MYSTERY BOX".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 21)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A EXCLUSIVE HORSE SKIN IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 22)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 2000 COINS IS GRANTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 23)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "A LEGENDARY MYSTERY BOX".ToString();
        }
      
        else if (PlayerPrefs.GetInt("reward_panel") == 24)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPEED BOOST POWER-UP IS GIFTED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 25)
        {
            mysterybox.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "HIGH VALUE MYSTERY BOX".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 26)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A BONUS OF 500 COINS IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 27)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "AN ADVANCED JOCKEY CARD IS AWARDED".ToString();
        }
        else if (PlayerPrefs.GetInt("reward_panel") == 28)
        {
            dialog_box_coin.SetActive(true);
            dialog_box_coin_TITLE_TEXT.text = "REWARD".ToString();
            dialog_box_coin_TEXT.text = "A SPECIAL TROPHY AND 10000 COINS IS AWARDED".ToString();
        }      
    }
    public void awarded_achievement_closed()
    {
        if (mysterybox.activeSelf)
        {
            mysterybox.SetActive(false);
        }
        if (dialog_box_coin.activeSelf)
        {
            dialog_box_coin.SetActive(false);
        }       
    }    
    public void achievements_updated()
    {
        for (int aa = 0; aa <= 28; aa++)
        {
            if (aa == 0)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "BEGINNER'S LUCK".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN YOUR FIRST SINGLE-PLAYER RACE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A BEGINNER-LEVEL HORSE".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 1)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "SEASONED RIDER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN 20 SINGLE-PLAYER RACES".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A NEW TRACK ENVIRONMENT".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 2)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "MASTER OF TRACK".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN 25 SINGLE-PLAYER RACES".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A SPECIAL HORSE SKIN".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 3)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "SOCIAL BUTTERFLY".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "PATICIPATE IN YOUR FIRST MULTIPLAYER RACE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "EARN A MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 4)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "RACE ENTHUSIAST".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "PATICIPATE IN 10 MULTIPLAYER RACES".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A NEW JOCKEY".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 5)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "CHAMPION RACER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN YOUR FIRST MULTIPLAYER RACE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A BONUS OF 500 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 6)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "VETERAN COMPETITOR".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN 10 MULTIPLAYER RACES".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A HIGH VALUE MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 7)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "GRAND PRIX CHAMPION".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN 10 MULTIPLAYER RACES".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A PREMIUM HORSE SKIN".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 8)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "STEADY PROGRESS".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "REACH LEVEL 10 IN THE GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVED 1000 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 9)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "SEASONED VETERAN".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "REACH LEVEL 25 IN THE GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A SPECIAL JOCKEY SKIN".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            if (aa == 10)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "DEDICATED PLAYER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "REACH LEVEL 50 IN THE GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE 5000 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 11)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "COIN COLLECTOR".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "EARN A TOTAL OF 10000 COINS".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A RARE MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 12)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "TREASURE HUNTER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "EARN A TOTAL OF 50000 COINS".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A BONUS OF 10000 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 13)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "WEALTHY TYCOON".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "EARN A TOTAL OF 100000 COINS".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A LEGENGARY HORSE SKIN".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 14)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "STEADY STRIDE".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "PARTICIPATE IN 3 RACES WITHOUT FALLING BEHIND".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A SPEED BOOST POWER-UP".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 15)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "TRACK CONQUEROR".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN A RACE ON EACH TRACK ENVIRONMENT".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A SPECIAL BOARD STICKER".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 16)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "LUCKY ROLL".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "LAND ON A HIGH VALUE SEGMENT IN THE ROLL DICE MINI GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A BONUS OF 200 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 17)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "SPIN MASTER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "LAND ON A HIGH VALUE SEGMENT IN THE SPIN WHEEL MINI GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A RARE MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 18)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "MYSTERY UNVEILED".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A MYSTERY BOX IN THE SPIN WHEEL MINI GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A SPECIAL JOCKEY CARD".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 19)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "TRACK EXPLORER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A NEW TRACK ENVIRONMENT".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A BEGINNER-LEVEL JOCKEY".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            if (aa == 20)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "STICKER COLLECTOR".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A NEW BOARD STICKER".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 21)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "HORSE WHISPERER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UPGRADE A HORSE TO ITS MAXIMUM LEVEL".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A EXCLUSIVE HORSE SKIN".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 22)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "JOCKY CHAMPION".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UPGRADE A JOCKEY TO ITS MAXIMUM LEVEL".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE 2000 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 23)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "MASTER OF CUSTOMIZATION".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "APPLY A SPECIAL SKIN TO YOUR HORSE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A LEGENDARY MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 24)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "ELITE RACER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "WIN A RACE WITHOUT USING ANY SPECIAL CARDS".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A SPEED BOOST POWER-UP".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 25)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "STRATEGIC GENIUS".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "USE A SPECIAL CARD TO SECURE VICTORY IN A RACE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK A HIGH-VALUE MYSTERY BOX".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 26)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "PERSEVERANCE PAYS OFF".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "COMPLETE 3 RACES IN A ROW WITHOUT WINNING TO UNLOCK A CONSOLATION PRIZE".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE 500 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 27)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "TRAILBLAZER".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "COMPLETE A RACE WITH A SIGNIFICANT LEAD OVER YOUR OPPONENTS".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK AN ADVANCED JOCKEY CARD".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
            else if (aa == 28)
            {
                content_go.transform.GetChild(aa).GetChild(2).gameObject.transform.GetComponent<TMP_Text>().text = "GRAND ACHIEVEMENT".ToString();//title
                content_go.transform.GetChild(aa).GetChild(3).gameObject.transform.GetComponent<TMP_Text>().text = "UNLOCK ALL OTHER ACHIEVEMENTS IN THE GAME".ToString();//top_description
                content_go.transform.GetChild(aa).GetChild(5).gameObject.transform.GetComponent<TMP_Text>().text = "RECEIVE A SPECIAL TROPHY AND 10000 COINS".ToString();//below_description
                content_go.transform.GetChild(aa).GetChild(4).gameObject.SetActive(true);
                if (PlayerPrefs.GetInt("achievements" + aa) == 1)
                {
                    if (PlayerPrefs.GetInt("claim_btn" + aa) == 1)
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIMED".ToString();//button
                    }
                    else
                    {
                        content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = true;
                        content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "CLAIM".ToString();//button
                    }

                }
                else
                {
                    content_go.transform.GetChild(aa).GetChild(4).gameObject.GetComponent<Button>().interactable = false;
                    content_go.transform.GetChild(aa).GetChild(4).GetChild(0).gameObject.transform.GetComponent<TMP_Text>().text = "LOCKED".ToString();//button
                }
            }
        }
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}