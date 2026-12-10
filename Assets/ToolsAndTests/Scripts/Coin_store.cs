using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Coin_store : MonoBehaviour
{
    public GameObject final_panel,Main_coin_panel;
    public int currently_clicked = 0;
    public TMP_Text buy_text, buy_text_description;
    // Start is called before the first frame update
    void Start()
    {
        currently_clicked = 0;
    }

    // Update is called once per frame
    void Update()
    {
       // print("afterlogin " + PlayerPrefs.GetInt("avatar_man_selected"));
        //print("ggggggggggggggggggggggggggg " + PlayerPrefs.GetInt("achievements" + 0));
    }
    public void closed_main_panel()
    {
        Main_coin_panel.SetActive(false);
    }
   
    public void buy_(int zz)
    {
        currently_clicked = zz;
        buy_panel();
    }
    public void final_byer()
    {
        if (currently_clicked == 1)
        {
            Purchaser._instance.buyCoin_1();
        }
        else if (currently_clicked == 3)
        {
            Purchaser._instance.buyCoin_3();
        }
        else if (currently_clicked == 6)
        {
            Purchaser._instance.buyCoin_6();
        }
        else if (currently_clicked == 10)
        {
            Purchaser._instance.buyCoin_10();
        }
        else if (currently_clicked == 15)
        {
            Purchaser._instance.buyCoin_15();
        }
        else if (currently_clicked == 30)
        {
            Purchaser._instance.buyCoin_30();
        }
        else if (currently_clicked == 50)
        {
            Purchaser._instance.buyCoin_50();
        }
        else if (currently_clicked == 100)
        {
            Purchaser._instance.buyCoin_100();
        }
        else if (currently_clicked == 150)
        {
            Purchaser._instance.buyCoin_150();
        }
    }  
    public void buy_panel()
    {
        if (currently_clicked == 1)
        {
            buy_text.text = "250 Coins: $1".ToString();
            buy_text_description.text = "A suitable package for basic in-game transactions and upgrades".ToString();
        }
        else if (currently_clicked == 3)
        {
            buy_text.text = "1000 Coins: $3".ToString();
            buy_text_description.text = "Medium-sized package offering more coins at a discounted rate".ToString();
        }
        else if (currently_clicked == 6)
        {
            buy_text.text = "5000 Coins: $6".ToString();
            buy_text_description.text = "Larger package providing a significant amount of coins for various in-game purchases".ToString();
        }
        else if (currently_clicked == 10)
        {
            buy_text.text = "10000 Coins: $10".ToString();
            buy_text_description.text = "Extended package offering even more coins at a reasonable price point".ToString();
        }
        else if (currently_clicked == 15)
        {
            buy_text.text = "20000 Coins: $15".ToString();
            buy_text_description.text = "Deluxe package for players looking to make substantial in-game transactions".ToString();
        }
        else if (currently_clicked == 30)
        {
            buy_text.text = "50000 Coins: $30".ToString();
            buy_text_description.text = "Premium package catering to players who require a large amount of coins for extensive customization and upgrades".ToString();
        }
        else if (currently_clicked == 50)
        {
            buy_text.text = "100000 Coins: $50".ToString();
            buy_text_description.text = "Exclusive package offering a generous amount of coins for advanced in-game progression".ToString();
        }
        else if (currently_clicked == 100)
        {
            buy_text.text = "500000 Coins: $100".ToString();
            buy_text_description.text = "Ultimate package providing a substantial number of coins for significant in-game enhancements".ToString();
        }
        else if (currently_clicked == 150)
        {
            buy_text.text = "1000000 Coins: $150".ToString();
            buy_text_description.text = "Supreme package for players seeking a massive boost in coins for extensive customization and progression".ToString();
        }

        final_panel.SetActive(true);
    }
    public void buy_panel_closed()
    {
        final_panel.SetActive(false);
    }
}