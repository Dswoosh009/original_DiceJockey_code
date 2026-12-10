using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class uniqueid_ : MonoBehaviour
{
    public int rand_counter = 0;
    public TMP_Text unique_ids;
    public string charsALL_game = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    public string  game_myrandomstring;
    public GameObject club_unique_id_generat,smallloading;
    // Start is called before the first frame update
    void OnEnable()
    {      
        charsALL_game = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        StartCoroutine(menu_unique_id_generatedzzzz());
       
    }
    IEnumerator menu_unique_id_generatedzzzz()
    {
        yield return new WaitForSeconds(3.5f);
        if (!PlayerPrefs.HasKey("uniqueid") || PlayerPrefs.GetString("uniqueid") == null || PlayerPrefs.GetString("uniqueid") == "")
        {          
            StartCoroutine(menu_unique_id_generated());
        }
        else
        {    
            StartCoroutine(unique_fn());
        }
    }
        IEnumerator menu_unique_id_generated()
    {
        string charsALL_game = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        game_myrandomstring = "";
        yield return new WaitForSeconds(0.1f);
        for (int aa = 0; aa <2; aa++)
        {
            int rand = UnityEngine.Random.Range(0, 61);
            game_myrandomstring = game_myrandomstring + charsALL_game[rand];

        }
       
        yield return new WaitForSeconds(0.1f);
            game_myrandomstring += "-";
        for (int aa = 0; aa < 2; aa++)
        {
            int rand = UnityEngine.Random.Range(0, 61);
            game_myrandomstring = game_myrandomstring + charsALL_game[rand];

        }
        yield return new WaitForSeconds(0.1f);
            game_myrandomstring += "-";
        for (int aa = 0; aa < 2; aa++)
        {
            int rand = UnityEngine.Random.Range(0, 61);
            game_myrandomstring = game_myrandomstring + charsALL_game[rand];

        }
        yield return new WaitForSeconds(0.5f);
           
            PlayerPrefs.SetString("uniqueid", game_myrandomstring);
            unique_ids.text = "PLAYER ID : " + game_myrandomstring.ToString();
            StartCoroutine("unique_fn");
    }
    IEnumerator unique_fn()
    {      
        PlayerPrefs.SetString("uniqueid", game_myrandomstring);
      
        yield return new WaitForSeconds(0.5f);

        PlayerPrefs.SetString("uniqueid", game_myrandomstring);
        unique_ids.text = "PLAYER ID : " + game_myrandomstring.ToString();
        club_unique_id_generat.SetActive(true);
        smallloading.SetActive(false);      
    }  
}