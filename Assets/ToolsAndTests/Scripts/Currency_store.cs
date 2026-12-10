using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Currency_store : MonoBehaviour
{
    public GameObject final_panel, Main_coin_panel;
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
            Purchaser._instance.buyCurrency_1();
        }
        else if (currently_clicked == 2)
        {
            Purchaser._instance.buyCurrency_2();
        }
        else if (currently_clicked == 3)
        {
            Purchaser._instance.buyCurrency_3();
        }
        else if (currently_clicked == 4)
        {
            Purchaser._instance.buyCurrency_4();
        }
        else if (currently_clicked == 5)
        {
            Purchaser._instance.buyCurrency_5();
        }
        else if (currently_clicked == 10)
        {
            Purchaser._instance.buyCurrency_10();
        }
        else if (currently_clicked == 20)
        {
            Purchaser._instance.buyCurrency_20();
        }       
    }
    public void buy_panel()
    {
        if (currently_clicked == 1)
        {
            buy_text.text = "2 IGC: $1".ToString();
            buy_text_description.text = "Small package offering a minimal amount of in-game currency for basic transactions".ToString();
        }
        else if (currently_clicked == 2)
        {
            buy_text.text = "5 IGC: $2".ToString();
            buy_text_description.text = "Medium-sized package providing more IGC at an affordable price".ToString();
        }
        else if (currently_clicked == 3)
        {
            buy_text.text = "10 IGC: $3".ToString();
            buy_text_description.text = "Larger package offering a significant amount of in-game currency for various purchases".ToString();
        }
        else if (currently_clicked == 4)
        {
            buy_text.text = "15 IGC: $4".ToString();
            buy_text_description.text = "Enhanced package catering to players who require a larger amount of IGC for advanced transaction".ToString();
        }
        else if (currently_clicked == 5)
        {
            buy_text.text = "20 IGC: $5".ToString();
            buy_text_description.text = "Premium package providing a generous amount of in-game currency for extensive customization and upgrades".ToString();
        }
        else if (currently_clicked == 10)
        {
            buy_text.text = "50 IGC: $10".ToString();
            buy_text_description.text = "Deluxe package offering a substantial number of IGC for significant in-game enhancements".ToString();
        }
        else if (currently_clicked == 20)
        {
            buy_text.text = "100 IGC: $20".ToString();
            buy_text_description.text = "Ultimate package providing a massive boost in IGC for extensive customization and progression".ToString();
        }      

        final_panel.SetActive(true);
    }
    public void buy_panel_closed()
    {
        final_panel.SetActive(false);
    }
}