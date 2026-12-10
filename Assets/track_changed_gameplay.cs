using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class track_changed_gameplay : MonoBehaviour
{
    // Start is called before the first frame update

    // public GameObject[] tracks_object;

    // Start is called before the first frame update
    void Start()
    {
        for (int aa = 0; aa <= 2; aa++)
        {
            //    tracks_object[aa].SetActive(false);
        }
        // tracks_object[PlayerPrefs.GetInt("tracks_skin_selected")].SetActive(true);  
        /*
        if (PlayerPrefs.GetInt("tracks_skin_selected")== 0 )
        {
            PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 0, 1);
            DataCollector.instance.SetValues();
        }
        else if(PlayerPrefs.GetInt("tracks_skin_selected") == 1)
        {
            PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 1, 1);
            DataCollector.instance.SetValues();
        }
        else if (PlayerPrefs.GetInt("tracks_skin_selected") == 2)
        {
            PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 2, 1);
            DataCollector.instance.SetValues();
        }
        if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 0) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 1) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 2) == 1)
        {
             PlayerPrefs.SetInt("achievements_lvl" + 15, 1);            
            DataCollector.instance.SetValues();
        }
        */
    }   

    // Update is called once per frame
    void Update()
    {
        
    }
}
