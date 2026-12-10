using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Club_unique_idz : MonoBehaviour
{ 
    public GameObject  club_databasez;
 
    // Start is called before the first frame update
    void OnEnable()
    { 
         StartCoroutine(club_btn_on());   
    }
   
    IEnumerator club_btn_on()
    {
        yield return new WaitForSeconds(0.1f);             
       
        club_databasez.SetActive(true); 
    }
    
}