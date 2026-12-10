using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class horsenumber : MonoBehaviour
{
  //  public static horsenumber instance;
    public GameObject WinParticle { get => _winParticleObj; }
    public GameObject[] Trophies { get => _trophies; }
    public TextMeshPro Position_tmp { get => _position_tmp; }

    public TextMeshProUGUI numbrL, numberR;
    public GameObject bodyhorse, bodyhorse2, bodyjockey;
    public Material[] materials, materials1;
    public GameObject[] bodyhorse8; 
    public Material[] materials8;
    public Material[] materials9;
    public Material[] materials10;
    public Material[] materials11;
    public Animator jo_anim;
    [SerializeField]
    private GameObject _arrowObj;
    [SerializeField]
    private GameObject _winParticleObj;
    [SerializeField]
    private GameObject[] _trophies;
    [SerializeField]
    private TextMeshPro _position_tmp; 
    // Start is called before the first frame update
    void Awake()
    {
       /*
        if (instance == null)
        {
            instance = this;
        }
        DontDestroyOnLoad(this);
       */
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void chngecolor(int horse,int jockey, bool isPlayer = false)
    {
  
        if (horse >= 0 && horse <= 1)
        {           
            bodyhorse.GetComponent<SkinnedMeshRenderer>().material = materials[horse];
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }
        else if (horse >= 2 && horse <= 7)
        {     
            bodyhorse2.GetComponent<SkinnedMeshRenderer>().material = materials[horse];
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }
        else if (horse >= 8 && horse <= 11)
        {
           // print("horsewwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww " + horse);
            if (horse == 8)
            {
                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials8[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = false;
            }
            else if (horse == 9)
            {
                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials9[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
            else if (horse == 10)
            {

                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials10[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
            else if (horse == 11)
            {

                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials11[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }
        else if (horse >= 12 && horse <= 17)
        {
           
            for (int aa = 0; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);
            }
            this.gameObject.transform.GetChild(0).GetChild(horse-9).gameObject.SetActive(true);
            this.gameObject.GetComponent<horse_dispalyed_among_3>().special_horse_dispalyed_update();
                
        }
            if (isPlayer)
        {
            _arrowObj.SetActive(true);
        }
        //   bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[jockey];
        //Tween myTween = bodyhorse.GetComponent<SkinnedMeshRenderer>().material.DOFloat(6.0f, "_MKGlowTexStrength", 1f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
     
        bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[PlayerPrefs.GetInt("dress_counter_check") + 4* PlayerPrefs.GetInt("Selectedjockey")];  
    }   
    public void chngecolordisplay_jockey()
    {       
        bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[PlayerPrefs.GetInt("Selectedjockeydisplay")];
    }
    public void random_color_jockey()
    {
        bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[Random.Range(0,39)];
    }
    public void chngecolor_jockey()
    {
       // bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[PlayerPrefs.GetInt("dress_counter_check") + 4 * PlayerPrefs.GetInt("Selectedjockey")];
    }
    public void chngecolor_otherhorses(int horse)
    {
      
        if (horse >= 0 && horse <= 1)
        {
        
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_update_otherThanPlayer_first2();
            bodyhorse.GetComponent<SkinnedMeshRenderer>().material = materials[horse];
            
         
        }
        else if (horse >= 2 && horse <= 7)
        {
           // print("horsesssssssssss  " + horse);
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_update_otherThanPlayer_second3_8();
            bodyhorse2.GetComponent<SkinnedMeshRenderer>().material = materials[horse];
           // this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }
        else if (horse >= 8 && horse <= 11)
        {
           // print("horsesssssssssss  " + horse);
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
            this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_update_otherThanPlayer_second9_12();
            if (horse == 8)
            {
                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials8[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = false;
            }
            else if (horse == 9)
            {
                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials9[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
            else if (horse == 10)
            {

                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials10[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
            else if (horse == 11)
            {

                for (int aa = 0; aa <= 7; aa++)
                {
                    bodyhorse8[aa].GetComponent<SkinnedMeshRenderer>().material = materials11[aa];
                }
                bodyhorse8[2].GetComponent<SkinnedMeshRenderer>().enabled = true;
            }
           // this.gameObject.GetComponent<horse_dispalyed_among_3>().horse_dispalyed_update();
        }       
        
        //   bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[jockey];
        //Tween myTween = bodyhorse.GetComponent<SkinnedMeshRenderer>().material.DOFloat(6.0f, "_MKGlowTexStrength", 1f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);

       // bodyjockey.GetComponent<SkinnedMeshRenderer>().material = materials1[PlayerPrefs.GetInt("dress_counter_check") + 4 * PlayerPrefs.GetInt("Selectedjockey")];
    }
}