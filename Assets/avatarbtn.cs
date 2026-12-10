using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class avatarbtn : MonoBehaviour
{
    public GameObject avatar_panel, horses;
    public GameObject[] all_avatars, all_avatars_btn;
    // Start is called before the first frame update
    void Start()
    {
        for (int aa = 0; aa <= 5; aa++)
        {
            if (aa == PlayerPrefs.GetInt("avatar_num",0))
            {
                all_avatars[aa].SetActive(true);                
                all_avatars_btn[aa].transform.GetComponent<Button>().interactable = false;
                all_avatars_btn[aa].transform.GetChild(0).gameObject.SetActive(false);
                all_avatars_btn[aa].transform.GetChild(1).gameObject.GetComponent<Image>().color= new Color(0.80f, 0.80f, 0.80f, 1.0f);
                all_avatars_btn[aa].transform.GetChild(2).gameObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 1.0f);
                all_avatars_btn[aa].transform.GetChild(3).gameObject.GetComponent<TMP_Text>().color = new Color(0f, 0f, 0f, 1.0f);
            }
            else
            {
                all_avatars[aa].SetActive(false);
                all_avatars_btn[aa].transform.GetComponent<Button>().interactable = true;
                all_avatars_btn[aa].transform.GetChild(0).gameObject.SetActive(true);
                all_avatars_btn[aa].transform.GetChild(1).gameObject.GetComponent<Image>().color = new Color(0.80f, 0.80f, 0.80f, 0.0f);
                all_avatars_btn[aa].transform.GetChild(2).gameObject.GetComponent<Image>().color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
                all_avatars_btn[aa].transform.GetChild(3).gameObject.GetComponent<TMP_Text>().color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            }
        }
       
    }

    public void avatar_btns(int select)
    {
        PlayerPrefs.SetInt("avatar_num", select);
        for (int aa = 0; aa <= 5; aa++)
            {
                if (aa == select)
                {
                    all_avatars[aa].SetActive(true);                
                    all_avatars_btn[aa].transform.GetComponent<Button>().interactable = false;
                    all_avatars_btn[aa].transform.GetChild(0).gameObject.SetActive(false);
                    all_avatars_btn[aa].transform.GetChild(1).gameObject.GetComponent<Image>().color = new Color(0.80f, 0.80f, 0.80f, 1.0f);
                    all_avatars_btn[aa].transform.GetChild(2).gameObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 1.0f);
                    all_avatars_btn[aa].transform.GetChild(3).gameObject.GetComponent<TMP_Text>().color = new Color(0f, 0f, 0f, 1.0f);
                }
                else
                {
                    all_avatars[aa].SetActive(false);
                    all_avatars_btn[aa].transform.GetComponent<Button>().interactable = true;
                    all_avatars_btn[aa].transform.GetChild(0).gameObject.SetActive(true);
                    all_avatars_btn[aa].transform.GetChild(1).gameObject.GetComponent<Image>().color = new Color(0.80f, 0.80f, 0.80f, 0.0f);
                    all_avatars_btn[aa].transform.GetChild(2).gameObject.GetComponent<Image>().color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
                    all_avatars_btn[aa].transform.GetChild(3).gameObject.GetComponent<TMP_Text>().color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
                }       
        }
     
        if (PlayerPrefs.GetInt("avatar_num") == 1 || PlayerPrefs.GetInt("avatar_num") == 2)
        {
            horses.transform.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }
        else if (PlayerPrefs.GetInt("avatar_num") == 5)
        {
            horses.transform.GetComponent<horse_dispalyed_among_3>().special_horse_dispalyed_update();
        }
       
    }
    public void avatarbtnz()
    {
        PlayerPrefs.SetInt("avatar_num", 0);
        avatar_panel.SetActive(true);
    }
    public void avatarbtnz_closed()
    {
        avatar_panel.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
