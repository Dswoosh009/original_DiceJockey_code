using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class mysterybox_script : MonoBehaviour
{
    public bool alowopen = true;
    public bool Closebox = true;
    public bool buyitemboxintheshop = true;
    public GameObject showieffcts;
    public GameObject anim_controller;
    public Text yourrandumitembox;

    public Text showtexbox;
    // Start is called before the first frame update
    void Start()
    {
        Closebox = true;
        alowopen = true;
    }
    private void OnEnable()
    {
        openbox();
    }
  
    /// <summary>
    /// hiện box
    /// </summary>
    public void openbox()
    {
        anim_controller.SetActive(true);
        anim_controller.gameObject.GetComponent<Animator>().enabled = true;
        anim_controller.GetComponent<Animator>().SetBool("box", true);
    }
    /// <summary>
    /// mở hộp quà
    /// </summary>
    public void tabtothebox()
    {
        if (alowopen)
        {
            alowopen = false;
            StartCoroutine(DelayforOpen());
            anim_controller.GetComponent<Animator>().Play("mian", 0);
            anim_controller.GetComponent<Animator>().SetBool("open", true);
            randumiteminthebox();
            showieffcts.SetActive(true);
        }
        Closebox = false;
        StartCoroutine(delayOpen());

    }

    IEnumerator DelayforOpen()
    {
        yield return new WaitForSeconds(5);
        alowopen = true;
    }
    /// <summary>
    /// đóng hộp quà
    /// </summary>
    public void tabtoclosebox()
    {

        if (Closebox)
        {
            showieffcts.SetActive(false);

            anim_controller.GetComponent<Animator>().SetBool("open", false);
            anim_controller.GetComponent<Animator>().SetBool("box", false);
            yourrandumitembox.gameObject.SetActive(false);
            showtexbox.gameObject.SetActive(false);
            anim_controller.GetComponent<Animator>().enabled = false;
            anim_controller.SetActive(false);
            if (buyitemboxintheshop == false)
            {
                //StartCoroutine(playopenmenumainsocore());
            }
            else if (buyitemboxintheshop)
            {
               /// buyitemboxintheshop = false;
            }
        }
    }
    IEnumerator delayOpen()
    {
        yield return new WaitForSeconds(2);
        Closebox = true;
    }

    public void randumiteminthebox()
    {
        int ranitem = Random.Range(0, 4);
        int coin = 0;
            if (PlayerPrefs.GetInt("reward_panel") == 3)
            {
                ranitem = 0;
            }
            else
            {
                ranitem = Random.Range(1, 4);
            }
            switch (ranitem)
            {
                case 0:                
                    coin = 500;
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 500);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 500);
                yourrandumitembox.text = "500 COINS ARE GRANTED";
               
                DataCollector.instance.setCoins();
                break;
                case 1:             
                    coin = 1000;
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1000);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 1000);
                yourrandumitembox.text = "1000 COINS ARE GRANTED";
               
                DataCollector.instance.setCoins();
                break;
                case 2:              
                    coin = 1500;
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1500);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 1500);
                yourrandumitembox.text = "1500 COINS ARE GRANTED";
                DataCollector.instance.setCoins();

                break;
                case 3:              
                    coin = 1200;
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1200);
                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 1200);
                yourrandumitembox.text = "1200 COINS ARE GRANTED";
                DataCollector.instance.setCoins();
                break;
                default:
                    break;
            }
        yourrandumitembox.gameObject.SetActive(true);
        showtexbox.gameObject.SetActive(true);
        // onpenshop();
    }


    // Update is called once per frame
    void Update()
    {        
    }
}