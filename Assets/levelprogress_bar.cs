using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class levelprogress_bar : MonoBehaviour
{

    public TMP_Text level_progress_filled,level_current;
    public GameObject level_fileld_img;
    private float checking_count=0f;
    private float abab = 1f;
    private int xxab = 0;
    private bool one = true, two = true, three = true, four = true, five = true, six = true, seven = true, eight = true, nine = true, ten=true;
    public bool firsttime = true;
    // Start is called before the first frame update
    void Start()
    {
        firsttime = true;
        // checking_count = 125;
        if (!PlayerPrefs.HasKey("abc"))
        {
            PlayerPrefs.SetFloat("abc", 0F);
        }
       // Invoke("progress_values", 4);
        /**
        level_fileld_img.GetComponent<Image>().fillAmount = 0;      
     
        for(int xx=0;xx< checking_count; xx++)
        {
            
            if (xx % 50 == 0)
            {
                PlayerPrefs.SetFloat("abc", PlayerPrefs.GetFloat("abc")+1);
            }
        }
        level_current.text = PlayerPrefs.GetFloat("abc").ToString();

        checking_count = checking_count - 50*(PlayerPrefs.GetFloat("abc")-1);
        level_progress_filled.text = checking_count + "/" + (50 * PlayerPrefs.GetFloat("abc")).ToString();
        level_fileld_img.GetComponent<Image>().fillAmount = checking_count / (50 * PlayerPrefs.GetFloat("abc"));
        PlayerPrefs.SetFloat("abc", 0F);
        // abab = checking_count - (50 * (PlayerPrefs.GetFloat("abc")-1));
        // level_current.text = PlayerPrefs.GetFloat("abc").ToString();
        //level_progress_filled.text = (abab * PlayerPrefs.GetFloat("abc")) + "/"+(50 * PlayerPrefs.GetFloat("abc")).ToString();
        // level_fileld_img.GetComponent<Image>().fillAmount = (abab * PlayerPrefs.GetFloat("abc"))/ (50 * PlayerPrefs.GetFloat("abc"));
        **/

       
    }
  
    public void progress_values()
    {
        checking_count = PlayerPrefs.GetInt("EXP");
        if (checking_count >= 0 && checking_count <= 50)
        {
            level_current.text = "1".ToString();
            level_progress_filled.text = checking_count + "/" + "50".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = checking_count / 50;
        }

        else if (checking_count >= 51 && checking_count <= 150)
        {
            level_current.text = "2".ToString();
            abab = checking_count - 50;
            level_progress_filled.text = checking_count + "/" + "100".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 100;
        }
        else if (checking_count >= 151 && checking_count <= 300)
        {
            level_current.text = "3".ToString();
            abab = checking_count - 150;
            level_progress_filled.text = checking_count + "/" + "150".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 150;
        }

        else if (checking_count >= 301 && checking_count <= 500)
        {
            level_current.text = "4".ToString();
            abab = checking_count - 300;
            level_progress_filled.text = checking_count + "/" + "200".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 200;
        }
        else if (checking_count >= 501 && checking_count <= 750)
        {
            level_current.text = "5".ToString();
            abab = checking_count - 500;
            level_progress_filled.text = checking_count + "/" + "250".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 250;
        }
        else if (checking_count >= 751 && checking_count <= 1050)
        {
            level_current.text = "6".ToString();
            abab = checking_count - 700;
            level_progress_filled.text = checking_count + "/" + "300".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 300;
        }
        else if (checking_count >= 1051 && checking_count <= 1400)
        {
            level_current.text = "7".ToString();
            abab = checking_count - 1050;
            level_progress_filled.text = checking_count + "/" + "350".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 350;
        }
        else if (checking_count >= 1401 && checking_count <= 1800)
        {
            level_current.text = "8".ToString();
            abab = checking_count - 1400;
            level_progress_filled.text = checking_count + "/" + "400".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 400;
        }
        else if (checking_count >= 1801 && checking_count <= 2250)
        {
            level_current.text = "9".ToString();
            abab = checking_count - 1800;
            level_progress_filled.text = checking_count + "/" + "450".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 450;
        }
        else if (checking_count >= 2251 && checking_count <= 2750)
        {
            PlayerPrefs.SetInt("achievements_lvl" + 8, 1);//ACHIEVEMENT 9 
            level_current.text = "10".ToString();
            abab = checking_count - 2250;
            level_progress_filled.text = checking_count + "/" + "500".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 500;
        }
        else if (checking_count >= 2751 && checking_count <= 3300)
        {
            level_current.text = "11".ToString();
            abab = checking_count - 2750;
            level_progress_filled.text = checking_count + "/" + "550".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 550;
        }

        else if (checking_count >= 3301 && checking_count <= 3900)
        {
            level_current.text = "12".ToString();
            abab = checking_count - 3300;
            level_progress_filled.text = checking_count + "/" + "600".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 600;
        }
        else if (checking_count >= 3901 && checking_count <= 4550)
        {
            level_current.text = "13".ToString();
            abab = checking_count - 3900;
            level_progress_filled.text = checking_count + "/" + "650".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 650;
        }
        else if (checking_count >= 4551 && checking_count <= 5250)
        {
            level_current.text = "14".ToString();
            abab = checking_count - 4550;
            level_progress_filled.text = checking_count + "/" + "700".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 700;
        }
        else if (checking_count >= 5251 && checking_count <= 6000)
        {
            level_current.text = "15".ToString();
            abab = checking_count - 5250;
            level_progress_filled.text = checking_count + "/" + "750".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 750;
        }
        else if (checking_count >= 6001 && checking_count <= 6800)
        {
            level_current.text = "16".ToString();
            abab = checking_count - 6000;
            level_progress_filled.text = checking_count + "/" + "800".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 800;
        }
        else if (checking_count >= 6801 && checking_count <= 7450)
        {
            level_current.text = "17".ToString();
            abab = checking_count - 6800;
            level_progress_filled.text = checking_count + "/" + "850".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 850;
        }
        else if (checking_count >= 7451 && checking_count <= 8350)
        {
            level_current.text = "18".ToString();
            abab = checking_count - 7450;
            level_progress_filled.text = checking_count + "/" + "900".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 900;
        }
        else if (checking_count >= 8351 && checking_count <= 9300)
        {
            level_current.text = "19".ToString();
            abab = checking_count - 8350;
            level_progress_filled.text = checking_count + "/" + "950".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 950;
        }
        else if (checking_count >= 9301 && checking_count <= 10300)
        {
            level_current.text = "20".ToString();
            abab = checking_count - 9300;
            level_progress_filled.text = checking_count + "/" + "1000".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1000;
        }
        else if (checking_count >= 10301 && checking_count <= 11350)
        {
            level_current.text = "21".ToString();
            abab = checking_count - 10300;
            level_progress_filled.text = checking_count + "/" + "1050".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1050;
        }
        else if (checking_count >= 11351 && checking_count <= 12450)
        {
            level_current.text = "22".ToString();
            abab = checking_count - 11350;
            level_progress_filled.text = checking_count + "/" + "1100".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1100;
        }
        else if (checking_count >= 12451 && checking_count <= 13600)
        {
            level_current.text = "23".ToString();
            abab = checking_count - 12450;
            level_progress_filled.text = checking_count + "/" + "1150".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1150;
        }
        else if (checking_count >= 13601 && checking_count <= 14800)
        {
            level_current.text = "24".ToString();
            abab = checking_count - 13600;
            level_progress_filled.text = checking_count + "/" + "1200".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1200;
        }
        else if (checking_count >= 14801 && checking_count <= 16050)
        {
            PlayerPrefs.SetInt("achievements_lvl" + 9, 1);//ACHIEVEMENT 10 
            level_current.text = "25".ToString();
            abab = checking_count - 14800;
            level_progress_filled.text = checking_count + "/" + "1250".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1250;
        }
        else if (checking_count >= 16051 && checking_count <= 17350)
        {          
            level_current.text = "26".ToString();
            abab = checking_count - 16050;
            level_progress_filled.text = checking_count + "/" + "1300".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1300;
        }
        else if (checking_count >= 17351 && checking_count <= 18700)
        {
          
            level_current.text = "27".ToString();
            abab = checking_count - 17350;
            level_progress_filled.text = checking_count + "/" + "1350".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1350;
        }
        else if (checking_count >= 18701 && checking_count <= 20100)
        {
           
            level_current.text = "28".ToString();
            abab = checking_count - 18700;
            level_progress_filled.text = checking_count + "/" + "1400".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1400;
        }
        else if (checking_count >= 20101 && checking_count <= 21550)
        {
            
            level_current.text = "29".ToString();
            abab = checking_count - 20100;
            level_progress_filled.text = checking_count + "/" + "1450".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1450;
        }
        else if (checking_count >= 21551 && checking_count <= 23050)
        {
       
            level_current.text = "30".ToString();
            abab = checking_count - 21550;
            level_progress_filled.text = checking_count + "/" + "1500".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1500;
        }
        else if (checking_count >= 23051 && checking_count <= 24600)
        {
      
            level_current.text = "31".ToString();
            abab = checking_count - 23050;
            level_progress_filled.text = checking_count + "/" + "1550".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1550;
        }
        else if (checking_count >= 24601 && checking_count <= 26200)
        {
           
            level_current.text = "32".ToString();
            abab = checking_count - 24600;
            level_progress_filled.text = checking_count + "/" + "1600".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1600;
        }
        else if (checking_count >= 26201 && checking_count <= 27850)
        {
         
            level_current.text = "33".ToString();
            abab = checking_count - 26200;
            level_progress_filled.text = checking_count + "/" + "1650".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1650;
        }
        else if (checking_count >= 27851 && checking_count <= 29550)
        {
        
            level_current.text = "34".ToString();
            abab = checking_count - 27850;
            level_progress_filled.text = checking_count + "/" + "1700".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1700;
        }
        else if (checking_count >= 29551 && checking_count <= 31300)
        {
         
            level_current.text = "35".ToString();
            abab = checking_count - 29550;
            level_progress_filled.text = checking_count + "/" + "1750".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1750;
        }
        else if (checking_count >= 31301 && checking_count <= 33100)
        {
            
            level_current.text = "36".ToString();
            abab = checking_count - 31300;
            level_progress_filled.text = checking_count + "/" + "1800".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1800;
        }
        else if (checking_count >= 33101 && checking_count <= 34950)
        {
           
            level_current.text = "37".ToString();
            abab = checking_count - 33100;
            level_progress_filled.text = checking_count + "/" + "1850".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1850;
        }
        else if (checking_count >= 34951 && checking_count <= 36850)
        {
           
            level_current.text = "38".ToString();
            abab = checking_count - 34950;
            level_progress_filled.text = checking_count + "/" + "1900".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1900;
        }
        else if (checking_count >= 36851 && checking_count <= 38800)
        {
        
            level_current.text = "39".ToString();
            abab = checking_count - 36850;
            level_progress_filled.text = checking_count + "/" + "1950".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 1950;
        }
        else if (checking_count >= 38801 && checking_count <= 40800)
        {
            
            level_current.text = "40".ToString();
            abab = checking_count - 38800;
            level_progress_filled.text = checking_count + "/" + "2000".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2000;
        }
        else if (checking_count >= 40801 && checking_count <= 42850)
        {
           
            level_current.text = "41".ToString();
            abab = checking_count - 40800;
            level_progress_filled.text = checking_count + "/" + "2050".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2050;
        }
        else if (checking_count >= 42851 && checking_count <= 44950)
        {
          
            level_current.text = "42".ToString();
            abab = checking_count - 42850;
            level_progress_filled.text = checking_count + "/" + "2100".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2100;
        }
        else if (checking_count >= 44951 && checking_count <= 47100)
        {
         
            level_current.text = "43".ToString();
            abab = checking_count - 44950;
            level_progress_filled.text = checking_count + "/" + "2150".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2150;
        }
        else if (checking_count >= 47101 && checking_count <= 49300)
        {
            
            level_current.text = "44".ToString();
            abab = checking_count - 47100;
            level_progress_filled.text = checking_count + "/" + "2200".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2200;
        }
        else if (checking_count >= 49301 && checking_count <= 51550)
        {
           
            level_current.text = "45".ToString();
            abab = checking_count - 49300;
            level_progress_filled.text = checking_count + "/" + "2250".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2250;
        }
        else if (checking_count >= 51551 && checking_count <= 53850)
        {
         
            level_current.text = "46".ToString();
            abab = checking_count - 51550;
            level_progress_filled.text = checking_count + "/" + "2300".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2300;
        }
        else if (checking_count >= 53851 && checking_count <= 56200)
        {
         
            level_current.text = "47".ToString();
            abab = checking_count - 53850;
            level_progress_filled.text = checking_count + "/" + "2350".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2350;
        }
        else if (checking_count >= 56201 && checking_count <= 58600)
        {
           
            level_current.text = "48".ToString();
            abab = checking_count - 56200;
            level_progress_filled.text = checking_count + "/" + "2400".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2400;
        }
        else if (checking_count >= 58601 && checking_count <= 61050)
        {
          
            level_current.text = "49".ToString();
            abab = checking_count - 58600;
            level_progress_filled.text = checking_count + "/" + "2450".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2450;
        }
        else if (checking_count >= 61051 && checking_count <= 63550)
        {
            PlayerPrefs.SetInt("achievements_lvl" + 10, 1);//ACHIEVEMENT 11 AT LEVEL 50 
            level_current.text = "50".ToString();
            abab = checking_count - 61050;
            level_progress_filled.text = checking_count + "/" + "2500".ToString();
            level_fileld_img.GetComponent<Image>().fillAmount = abab / 2500;
        }

       
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && firsttime == true)
        {
            firsttime = false;
            progress_values();
        }
    }
}
