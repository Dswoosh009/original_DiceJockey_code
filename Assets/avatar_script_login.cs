using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class avatar_script_login : MonoBehaviour
{
    public GameObject avatars_default;
    public GameObject avatarz, avatarz1;
    private int lock_int = 0;
    public bool firsttime = true;
    public GameObject  avatar_panel;
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.SetString("checked", "no");
        firsttime = true;
        // PlayerPrefs.SetInt("Coins", 1000);
        if (!PlayerPrefs.HasKey("avatar_man_selected"))
        {
            PlayerPrefs.SetInt("avatar_man_selected", 0);
        }
        for (int aa = 0; aa <= 5; aa++)
        {
            if (aa == PlayerPrefs.GetInt("avatar_man_selected"))
            {
                avatarz.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
                avatarz1.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
            }
            else
            {
                avatarz.transform.GetChild(aa).transform.gameObject.SetActive(false);
                avatarz1.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
        }
        tickavtar_update();
        ChangeSprite();
    }
    public void avatar_panel_fun()
    {
        avatar_panel.SetActive(true);
    }
    public void avatar_panel_fun_closed()
    {
        avatar_panel.SetActive(false);
    }
    public void latecallz()
    {       
        tickavtar_update();
        ChangeSprite();
       // Invoke("check_changed_firbase_off", 4);
    }
    void check_changed_firbase_off()
    {
       // PlayerPrefs.SetInt("check_changed_firbase", 0);
    }
    void tickavtar_update()
    {
        for (int aa = 0; aa <= 5; aa++)
        {           
                avatars_default.transform.GetChild(aa).GetChild(1).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(2).transform.gameObject.SetActive(true);
                avatars_default.transform.GetChild(aa).GetChild(3).transform.gameObject.SetActive(false);
        
        }
        Invoke("ceckth", 0.05f);    
    }
    void ceckth()
    {
        avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(1).transform.gameObject.SetActive(false);
        avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(2).transform.gameObject.SetActive(false);
        avatars_default.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).GetChild(3).transform.gameObject.SetActive(true);
    }
    public void avatr_open(int aa)
    {
        PlayerPrefs.SetString("checked", "done");
        PlayerPrefs.SetInt("avatar_man_selected", aa);
        PlayerPrefs.SetInt("avatar_man_selected_login", aa);
        tickavtar_update();
        ChangeSprite();
    }
    public void ChangeSprite()
    {        
        for (int aa = 0; aa <= 5; aa++)
        {
            if (aa == PlayerPrefs.GetInt("avatar_man_selected"))
            {
                avatarz.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
                avatarz1.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
            }
            else
            {
                avatarz.transform.GetChild(aa).transform.gameObject.SetActive(false);
                avatarz1.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {       
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
           // print("loginnnnnnnnddddddddddddddddddddddddd " + PlayerPrefs.GetInt("avatar_man_selected"));
            firsttime = false;
            latecallz();
        }     
    }
}