using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization;
using System;
using UnityEngine.UI;

using UnityEngine.SceneManagement;
using TMPro;
public class horse_dispalyed_among_3 : MonoBehaviour
{
    public Avatar horse_avt1, horse_avt2, horse_avt3, horse_avt4, horse_avt5, horse_avt6, horse_avt7, horse_avt8, horse_avt9;
    public GameObject MyCharacter;
    public RuntimeAnimatorController animator_c1, animator_c2, animator_c3, animator_c4;
    public Animator animator;

    // Start is called before the first frame update
    void Awake()
    {
        animator = MyCharacter.GetComponent<Animator>(); 
        /*
        if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 0 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 1)
        {
                animator.runtimeAnimatorController = animator_c1;
                this.gameObject.GetComponent<Animator>().avatar = horse_avt1;
                this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
                this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 2 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 7)
        {
            animator.runtimeAnimatorController = animator_c2;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt2;
                this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
                this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);

        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 8 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 11)
        {
            animator.runtimeAnimatorController = animator_c3;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt3;
                this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
        }
        */
        Invoke("horse_dispalyed_update", 2);
    }
        public void special_horse_dispalyed_update()
        {
            if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") >= 12 && PlayerPrefs.GetInt("Selectedhorsedisplay_special") <= 17)
            {
                for (int aa = 0; aa <= 5; aa++)
                {
                        this.gameObject.transform.GetChild(0).GetChild(aa + 3).gameObject.SetActive(false);                    
                }
            this.gameObject.transform.GetChild(0).GetChild(PlayerPrefs.GetInt("Selectedhorsedisplay_special")-9).gameObject.SetActive(true);
            if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 12)
                {
                    this.gameObject.GetComponent<Animator>().avatar = horse_avt4;
                }
                else if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 13)
                {
                    this.gameObject.GetComponent<Animator>().avatar = horse_avt5;
                }
                else if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 14)
                {
                    this.gameObject.GetComponent<Animator>().avatar = horse_avt6;
                }
                else if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 15)
                {
                    this.gameObject.GetComponent<Animator>().avatar = horse_avt7;
                }
                else if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 16)
                {
                    this.gameObject.GetComponent<Animator>().avatar = horse_avt8;
                }                
                else if (PlayerPrefs.GetInt("Selectedhorsedisplay_special") == 17)
                {
                   this.gameObject.GetComponent<Animator>().avatar = horse_avt9;
                }
    
                animator.runtimeAnimatorController = animator_c4;
           
                             
                this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
                this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            }
        }
        public void horse_dispalyed_update()
        {     
        if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 0 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 1)
        {
            animator.runtimeAnimatorController = animator_c1;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt1;
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
                 for (int aa = 3; aa <= 8; aa++)
                {
                        this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
                }
        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 2 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 7)
        {
            animator.runtimeAnimatorController = animator_c2;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt2;
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            for (int aa = 3; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
            }
        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 8 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 11)
        {
            animator.runtimeAnimatorController = animator_c3;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt3;         
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);      
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);        
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
            for (int aa = 3; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
            }
        }
       
 
    }
    public void selectedanim()
    {
        if (SceneManager.GetActiveScene().name == "Main Menu Scene")
        {
            if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 0 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 1)
            {
                this.GetComponent<Animator>().SetInteger("horse", 0);
                //this.GetComponent<Animator>().SetInteger("horse", 1);
                //this.GetComponent<Animator>().SetInteger("horse", 2);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 2 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 7)
            {

                this.GetComponent<Animator>().SetInteger("horse", 10);
               // this.GetComponent<Animator>().SetInteger("horse", 11);
               // this.GetComponent<Animator>().SetInteger("horse", 12);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 8 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 11)
            {
                this.GetComponent<Animator>().SetInteger("horse", 20);
               // this.GetComponent<Animator>().SetInteger("horse", 21);
               // this.GetComponent<Animator>().SetInteger("horse", 22);
            }
           
        }        
    }
    public void horse_update_otherThanPlayer_first2()
    {
        animator.runtimeAnimatorController = animator_c1;
        this.gameObject.GetComponent<Animator>().avatar = horse_avt1;
        this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
        this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
        this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
    }
    public void horse_update_otherThanPlayer_second3_8()
    {
        animator.runtimeAnimatorController = animator_c2;
        this.gameObject.GetComponent<Animator>().avatar = horse_avt2;
        this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
        this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
        this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
    }
    public void horse_update_otherThanPlayer_second9_12()
    {
        animator.runtimeAnimatorController = animator_c3;
        this.gameObject.GetComponent<Animator>().avatar = horse_avt3;
        this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
        this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
        this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
    }
    public void horse_update_otherThanPlayer()
    {
        if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 0 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 1)
        {
            animator.runtimeAnimatorController = animator_c1;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt1;
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            for (int aa = 3; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
            }
        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 2 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 7)
        {
            animator.runtimeAnimatorController = animator_c2;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt2;
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
            for (int aa = 3; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
            }
        }
        else if (PlayerPrefs.GetInt("Selectedhorsedisplay") >= 8 && PlayerPrefs.GetInt("Selectedhorsedisplay") <= 11)
        {
            animator.runtimeAnimatorController = animator_c3;
            this.gameObject.GetComponent<Animator>().avatar = horse_avt3;
            this.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
            this.gameObject.transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
            for (int aa = 3; aa <= 8; aa++)
            {
                this.gameObject.transform.GetChild(0).GetChild(aa).gameObject.SetActive(false);      //specialhorse hide       
            }
        }


    }
}
